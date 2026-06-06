using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace EngineeringEnglishCoach.Api.Realtime;

public sealed class QwenRealtimeSpeechProxy
{
    private const string FrontendStart = "start";
    private const string FrontendAudio = "audio";
    private const string FrontendStop = "stop";

    private readonly IConfiguration _configuration;
    private readonly ILogger<QwenRealtimeSpeechProxy> _logger;
    private static readonly JsonSerializerOptions FrontendJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public QwenRealtimeSpeechProxy(IConfiguration configuration, ILogger<QwenRealtimeSpeechProxy> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task ProxyAsync(WebSocket browserSocket, CancellationToken cancellationToken)
    {
        var start = await ReceiveFrontendEventAsync(browserSocket, cancellationToken);
        if (start is null || !string.Equals(start.Type, FrontendStart, StringComparison.OrdinalIgnoreCase))
        {
            await SendFrontendEventAsync(browserSocket, new { type = "error", message = "Expected a start event before streaming audio." }, cancellationToken);
            await browserSocket.CloseAsync(WebSocketCloseStatus.ProtocolError, "Missing start event", cancellationToken);
            return;
        }

        var apiKey = ResolveApiKey();
        var model = _configuration["AI:RealtimeSpeechModel"] ?? "qwen3-asr-flash-realtime";
        var url = _configuration["AI:RealtimeSpeechUrl"] ?? "wss://dashscope.aliyuncs.com/api-ws/v1/realtime";
        var language = string.IsNullOrWhiteSpace(start.Language) ? "en" : start.Language!;

        using var dashscopeSocket = new ClientWebSocket();
        dashscopeSocket.Options.SetRequestHeader("Authorization", $"Bearer {apiKey}");
        dashscopeSocket.Options.SetRequestHeader("user-agent", "EngineeringEnglishCoach/1.0");

        var endpoint = new Uri($"{url}?model={Uri.EscapeDataString(model)}");
        _logger.LogInformation("Connecting realtime speech proxy to {Endpoint}", endpoint);
        await dashscopeSocket.ConnectAsync(endpoint, cancellationToken);

        await SendDashScopeEventAsync(dashscopeSocket, new
        {
            event_id = $"evt_{Guid.NewGuid():N}",
            type = "session.update",
            session = new
            {
                input_audio_format = "pcm",
                sample_rate = 16000,
                input_audio_transcription = new
                {
                    language
                },
                turn_detection = (object?)null
            }
        }, cancellationToken);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var relayDashScope = RelayDashScopeEventsAsync(dashscopeSocket, browserSocket, linkedCts.Token);
        var relayFrontend = RelayFrontendEventsAsync(browserSocket, dashscopeSocket, linkedCts.Token);

        var completed = await Task.WhenAny(relayDashScope, relayFrontend);
        linkedCts.Cancel();

        try
        {
            await completed;
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Realtime speech proxy ended with an error.");
        }

        if (dashscopeSocket.State is WebSocketState.Open or WebSocketState.CloseReceived)
        {
            await dashscopeSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "proxy closed", CancellationToken.None);
        }

        if (browserSocket.State is WebSocketState.Open or WebSocketState.CloseReceived)
        {
            await browserSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "proxy closed", CancellationToken.None);
        }
    }

    private async Task RelayFrontendEventsAsync(WebSocket browserSocket, ClientWebSocket dashscopeSocket, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && browserSocket.State == WebSocketState.Open)
        {
            var frontendEvent = await ReceiveFrontendEventAsync(browserSocket, cancellationToken);
            if (frontendEvent is null)
            {
                break;
            }

            switch (frontendEvent.Type)
            {
                case FrontendAudio when !string.IsNullOrWhiteSpace(frontendEvent.Audio):
                    await SendDashScopeEventAsync(dashscopeSocket, new
                    {
                        event_id = $"evt_{Guid.NewGuid():N}",
                        type = "input_audio_buffer.append",
                        audio = frontendEvent.Audio
                    }, cancellationToken);
                    break;
                case FrontendStop:
                    await SendDashScopeEventAsync(dashscopeSocket, new
                    {
                        event_id = $"evt_{Guid.NewGuid():N}",
                        type = "input_audio_buffer.commit"
                    }, cancellationToken);
                    await SendDashScopeEventAsync(dashscopeSocket, new
                    {
                        event_id = $"evt_{Guid.NewGuid():N}",
                        type = "session.finish"
                    }, cancellationToken);
                    return;
            }
        }
    }

    private async Task RelayDashScopeEventsAsync(ClientWebSocket dashscopeSocket, WebSocket browserSocket, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && dashscopeSocket.State == WebSocketState.Open)
        {
            var json = await ReceiveTextAsync(dashscopeSocket, cancellationToken);
            if (json is null)
            {
                break;
            }

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var type = root.TryGetProperty("type", out var typeElement) ? typeElement.GetString() : null;

            switch (type)
            {
                case "session.updated":
                    await SendFrontendEventAsync(browserSocket, new { type = "ready" }, cancellationToken);
                    break;
                case "conversation.item.input_audio_transcription.text":
                    var preview = string.Concat(
                        root.TryGetProperty("text", out var textElement) ? textElement.GetString() : string.Empty,
                        root.TryGetProperty("stash", out var stashElement) ? stashElement.GetString() : string.Empty);
                    await SendFrontendEventAsync(browserSocket, new { type = "partial", text = preview ?? string.Empty }, cancellationToken);
                    break;
                case "conversation.item.input_audio_transcription.completed":
                    await SendFrontendEventAsync(browserSocket, new
                    {
                        type = "final",
                        text = root.TryGetProperty("transcript", out var transcriptElement) ? transcriptElement.GetString() ?? string.Empty : string.Empty,
                        emotion = root.TryGetProperty("emotion", out var emotionElement) ? emotionElement.GetString() : null
                    }, cancellationToken);
                    break;
                case "conversation.item.input_audio_transcription.failed":
                    await SendFrontendEventAsync(browserSocket, new
                    {
                        type = "error",
                        message = root.TryGetProperty("error", out var failedError) && failedError.TryGetProperty("message", out var failedMessage)
                            ? failedMessage.GetString() ?? "Speech transcription failed."
                            : "Speech transcription failed."
                    }, cancellationToken);
                    return;
                case "error":
                    await SendFrontendEventAsync(browserSocket, new
                    {
                        type = "error",
                        message = root.TryGetProperty("error", out var errorElement) && errorElement.TryGetProperty("message", out var errorMessage)
                            ? errorMessage.GetString() ?? "Realtime speech service error."
                            : "Realtime speech service error."
                    }, cancellationToken);
                    return;
                case "session.finished":
                    await SendFrontendEventAsync(browserSocket, new { type = "finished" }, cancellationToken);
                    return;
            }
        }
    }

    private string ResolveApiKey()
    {
        return _configuration["AI:ApiKey"]
            ?? _configuration["OpenAI:ApiKey"]
            ?? Environment.GetEnvironmentVariable("AI_API_KEY")
            ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException("AI API key not configured.");
    }

    private static async Task SendDashScopeEventAsync(ClientWebSocket socket, object payload, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        await socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken);
    }

    private static async Task SendFrontendEventAsync(WebSocket socket, object payload, CancellationToken cancellationToken)
    {
        if (socket.State != WebSocketState.Open)
        {
            return;
        }

        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        await socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken);
    }

    private static async Task<FrontendSpeechEvent?> ReceiveFrontendEventAsync(WebSocket socket, CancellationToken cancellationToken)
    {
        var json = await ReceiveTextAsync(socket, cancellationToken);
        return json is null ? null : JsonSerializer.Deserialize<FrontendSpeechEvent>(json, FrontendJsonOptions);
    }

    private static async Task<string?> ReceiveTextAsync(WebSocket socket, CancellationToken cancellationToken)
    {
        var buffer = new byte[16 * 1024];
        using var stream = new MemoryStream();

        while (true)
        {
            var result = await socket.ReceiveAsync(buffer, cancellationToken);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                return null;
            }

            stream.Write(buffer, 0, result.Count);
            if (result.EndOfMessage)
            {
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }

    private sealed record FrontendSpeechEvent(string Type, string? Audio, string? Language);
}