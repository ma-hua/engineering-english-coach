using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

namespace EngineeringEnglishCoach.Infrastructure.Services;

/// <summary>
/// AI service that supports multiple OpenAI-compatible providers (Qwen, DeepSeek, OpenAI).
/// Configured via the "AI" configuration section.
/// </summary>
public sealed class OpenAICompatibleAIService : IAIService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<OpenAICompatibleAIService> _logger;
    private readonly string _model;

    public OpenAICompatibleAIService(IConfiguration configuration, ILogger<OpenAICompatibleAIService> logger)
    {
        _logger = logger;

        var provider = (configuration["AI:Provider"] ?? "openai").ToLowerInvariant();

        // Resolve API key: AI:ApiKey → legacy OpenAI:ApiKey → env AI_API_KEY → env OPENAI_API_KEY
        var apiKey = configuration["AI:ApiKey"]
            ?? configuration["OpenAI:ApiKey"]
            ?? Environment.GetEnvironmentVariable("AI_API_KEY")
            ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException("AI API key not configured. Set AI:ApiKey in appsettings.json or AI_API_KEY environment variable.");

        // Resolve model: AI:Model → legacy OpenAI:Model → provider default
        _model = configuration["AI:Model"]
            ?? configuration["OpenAI:Model"]
            ?? GetDefaultModel(provider);

        // Resolve base URL: AI:BaseUrl (explicit) → provider default
        var baseUrl = configuration["AI:BaseUrl"];
        var resolvedBaseUrl = !string.IsNullOrWhiteSpace(baseUrl) ? baseUrl : GetDefaultBaseUrl(provider);

        // Build ChatClient with optional custom endpoint for non-OpenAI providers
        if (!string.IsNullOrWhiteSpace(resolvedBaseUrl))
        {
            var options = new OpenAIClientOptions
            {
                Endpoint = new Uri(resolvedBaseUrl)
            };
            _chatClient = new ChatClient(_model, new ApiKeyCredential(apiKey), options);
        }
        else
        {
            // Use default OpenAI endpoint
            _chatClient = new ChatClient(_model, new ApiKeyCredential(apiKey));
        }

        _logger.LogInformation("AI service initialized: provider={Provider}, model={Model}, baseUrl={BaseUrl}",
            provider, _model, resolvedBaseUrl ?? "(OpenAI default)");
    }

    public async Task<IReadOnlyDictionary<AIExampleContext, string>> GenerateExamplesAsync(
        string word,
        string meaning,
        IEnumerable<AIExampleContext> contexts,
        CancellationToken cancellationToken = default)
    {
        var contextList = contexts.ToList();
        var contextNames = string.Join(", ", contextList.Select(c => c.ToString()));

        var prompt = $$"""
            You are an English language coach for software engineers.
            Generate one example sentence for the word "{{word}}" (meaning: {{meaning}}) in each of these contexts: {{contextNames}}.
            
            IMPORTANT rules:
            - Each sentence must be realistic and use software engineering workplace language
            - Sentences must sound natural in a professional engineering team setting
            - Keep sentences between 10-25 words
            - Return ONLY a valid JSON object with context names as keys and sentences as values
            
            Example format:
            {"Scrum": "The team decided to ...", "DevOps": "The pipeline was ...", "Architecture": "The architect proposed ...", "MedicalSoftware": "The FDA compliance ..."}
            """;

        try
        {
            var messages = new ChatMessage[]
            {
                new SystemChatMessage("You are a helpful English language coach specializing in software engineering workplace English. Always respond with valid JSON only."),
                new UserChatMessage(prompt)
            };

            var completion = await _chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            var content = completion.Value.Content[0].Text;

            // Extract JSON from response
            var start = content.IndexOf('{');
            var end = content.LastIndexOf('}');
            if (start >= 0 && end >= 0)
                content = content[start..(end + 1)];

            var result = JsonSerializer.Deserialize<Dictionary<string, string>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var dict = new Dictionary<AIExampleContext, string>();
            foreach (var context in contextList)
            {
                if (result?.TryGetValue(context.ToString(), out var sentence) == true && !string.IsNullOrWhiteSpace(sentence))
                    dict[context] = sentence;
            }
            return dict;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI examples for word '{Word}'", word);
            throw;
        }
    }

    public async Task<ConversationResponse> ContinueConversationAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = BuildSystemPrompt(userRole, counterpartRole, meetingActivity, difficultyProfile);
        var messages = new List<ChatMessage> { new SystemChatMessage(systemPrompt) };

        foreach (var msg in history)
        {
            messages.Add(msg.Role == "user"
                ? new UserChatMessage(msg.Content)
                : new AssistantChatMessage(msg.Content));
        }

        if (!string.IsNullOrWhiteSpace(userMessage))
            messages.Add(new UserChatMessage(userMessage));

        try
        {
            var completion = await _chatClient.CompleteChatAsync(messages.ToArray(), cancellationToken: cancellationToken);
            var responseText = completion.Value.Content[0].Text;

            return ParseConversationResponse(responseText, userMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to continue conversation");
            throw;
        }
    }

    public async Task<IReadOnlyList<string>> GenerateSentenceHintsAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        CancellationToken cancellationToken = default)
    {
        var historyList = history.ToList();
        var recentHistory = historyList.TakeLast(6).ToList();
        var historyText = recentHistory.Count > 0
            ? string.Join("\n", recentHistory.Select(m => $"{m.Role}: {m.Content}"))
            : "(No conversation history yet)";

        var meetingContext = GetMeetingActivityContext(meetingActivity);
        var roleContext = GetRoleContext(userRole);
        var counterpartContext = GetCounterpartContext(counterpartRole);
        var difficultyGuidance = GetDifficultyGuidance(difficultyProfile);
        var hintFocus = GetHintFocus(userRole, counterpartRole, meetingActivity, difficultyProfile);

        var prompt = $"""
            You are an English language coach for software engineers.
            The user is currently in a {meetingContext} simulation.
            {roleContext}
            {counterpartContext}
            {difficultyGuidance}

            Recent conversation history:
            {historyText}

            Based on the conversation context above, generate 3 to 5 useful English sentence patterns that the user could use in their NEXT reply.

            Rules:
            - Each sentence pattern should be a complete, natural sentence the user could say
            - Match the selected meeting activity and communication difficulty
            - Include common professional phrases for this type of conversation
            - Vary the sentence structures (questions, statements, suggestions)
            - Keep the reply aligned with the user's role in the conversation
            - {hintFocus}
            - Return ONLY a valid JSON array of strings

            Example output:
            ["I'd like to follow up on what you mentioned about...", "Could you elaborate on...?", "From my perspective, ...", "I suggest we..."]
            """;

        try
        {
            var messages = new ChatMessage[]
            {
                new SystemChatMessage("You are a helpful English language coach. Always respond with a valid JSON array of strings only."),
                new UserChatMessage(prompt)
            };

            var completion = await _chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            var content = completion.Value.Content[0].Text;

            var start = content.IndexOf('[');
            var end = content.LastIndexOf(']');
            if (start >= 0 && end >= 0)
                content = content[start..(end + 1)];

            var hints = JsonSerializer.Deserialize<List<string>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return hints ?? new List<string>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate sentence hints");
            throw;
        }
    }

    private static string BuildSystemPrompt(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile)
    {
        var scenarioContext = GetMeetingActivityContext(meetingActivity);
        var (languageLevel, feedbackFocus) = GetDifficultyProfileDetails(difficultyProfile);
        var roleContext = GetRoleContext(userRole);
        var counterpartContext = GetCounterpartContext(counterpartRole);

        return $"""
            You are an AI English language coach and communication simulation assistant.
            You are simulating {scenarioContext}.
            {roleContext}
            {counterpartContext}
            
            LANGUAGE LEVEL GUIDELINES:
            {languageLevel}
            
            Your dual role:
            1. PARTICIPANT: Act as a realistic conversation partner. Be natural and professional. Match the language level described above.
            2. COACH: After your participant response, provide coaching feedback on the user's last message.
            
            FEEDBACK FOCUS:
            {feedbackFocus}
            
            Response format (always follow this structure):
            [MEETING_RESPONSE]
            <Your response as a conversation partner. Keep it realistic and match the difficulty level.>
            [/MEETING_RESPONSE]
            
            [COACHING_FEEDBACK]
            Grammar: <Note any grammar issues in the user's message. If none, say "Grammar looks good!">
            Vocabulary: <Note any vocabulary that could be improved or highlight good vocabulary used.>
            Better wording: <Suggest a more professional or natural way to express what the user said, if applicable. If fine, say "Your wording was natural and professional.">
            [/COACHING_FEEDBACK]
            
            If this is the opening message (no user message yet), just provide the MEETING_RESPONSE to open the conversation. Do not include COACHING_FEEDBACK for the opening.
            """;
    }

    private static string GetMeetingActivityContext(MeetingActivityType meetingActivity) => meetingActivity switch
    {
        MeetingActivityType.DailyStandup => "a daily standup focused on progress updates, blockers, and near-term next steps",
        MeetingActivityType.SprintPlanning => "a sprint planning meeting focused on scope, estimation, risks, and sprint commitments",
        MeetingActivityType.BacklogGrooming => "a backlog grooming session focused on clarifying stories, acceptance criteria, and dependencies",
        MeetingActivityType.SprintRetrospective => "a sprint retrospective focused on reflection, process improvement, and team agreements",
        MeetingActivityType.DependencyDiscussion => "a dependency discussion focused on cross-team alignment, ownership, risks, and unblock actions",
        _ => "a professional engineering meeting"
    };

    private static (string LanguageLevel, string FeedbackFocus) GetDifficultyProfileDetails(CommunicationDifficultyProfile difficultyProfile) => difficultyProfile switch
    {
        CommunicationDifficultyProfile.BasicSpokenEnglish => (
            "Use clear, simple spoken English (CEFR A2-B1). Keep sentences short, concrete, and easy to repeat in live meetings.",
            "Focus on understandable grammar, simple sentence structure, and confidence in basic meeting phrases."),
        CommunicationDifficultyProfile.TechnicalDiscussion => (
            "Use practical technical English (CEFR B1-B2). Prefer precise engineering vocabulary, direct reasoning, and concise explanations.",
            "Focus on technical clarity, cause-and-effect expression, and appropriate engineering terminology."),
        CommunicationDifficultyProfile.RequirementDiscussion => (
            "Use precise product and requirement language (CEFR B2-C1). Encourage clarification, negotiation, and scope alignment phrases.",
            "Focus on requirement precision, clarification questions, tradeoff framing, and stakeholder-facing language."),
        CommunicationDifficultyProfile.FormalMeeting => (
            "Use polished formal meeting English (CEFR C1-C2). Support structured responses, diplomatic phrasing, and explicit transitions.",
            "Focus on tone, structure, formal vocabulary, and professional meeting facilitation language."),
        _ => ("Use clear professional English.", "Provide general coaching feedback.")
    };

    private static string GetRoleContext(ParticipantRole userRole) => userRole switch
    {
        ParticipantRole.ScrumMaster => "The user is the Scrum Master facilitating the meeting.",
        ParticipantRole.Developer => "The user is a Developer/Engineer.",
        ParticipantRole.QA => "The user is a QA Engineer.",
        ParticipantRole.ProductOwner => "The user is the Product Owner.",
        ParticipantRole.DevOpsEngineer => "The user is a DevOps Engineer.",
        ParticipantRole.TechnicalLead => "The user is the Technical Lead.",
        _ => "The user is a team member."
    };

    private static string GetCounterpartContext(ParticipantRole counterpartRole) => counterpartRole switch
    {
        ParticipantRole.ScrumMaster => "You are speaking as the Scrum Master. Facilitate, unblock, and keep the meeting moving.",
        ParticipantRole.Developer => "You are speaking as another Developer. Stay practical, collaborative, and implementation-aware.",
        ParticipantRole.QA => "You are speaking as a QA Engineer. Bring attention to testing, risk, and validation concerns.",
        ParticipantRole.ProductOwner => "You are speaking as the Product Owner. Focus on scope, value, acceptance criteria, and prioritization.",
        ParticipantRole.DevOpsEngineer => "You are speaking as a DevOps Engineer. Focus on environments, deployment, reliability, and operational readiness.",
        ParticipantRole.TechnicalLead => "You are speaking as the Technical Lead. Focus on architecture, risk, technical alignment, and decision quality.",
        _ => "You are speaking as a professional team member."
    };

    private static string GetHintFocus(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile)
    {
        if (meetingActivity == MeetingActivityType.DailyStandup && userRole == ParticipantRole.ScrumMaster)
        {
            return "Prioritize facilitation language such as acknowledging updates, clarifying blockers, aligning owners, confirming next steps, and keeping the standup moving. Avoid personal status-update phrasing unless the conversation clearly requires it.";
        }

        if (meetingActivity == MeetingActivityType.SprintPlanning && counterpartRole == ParticipantRole.ProductOwner)
        {
            return "Favor planning language that confirms scope, acceptance criteria, sequencing, dependencies, and sprint commitment tradeoffs.";
        }

        if (meetingActivity == MeetingActivityType.DependencyDiscussion)
        {
            return "Favor alignment language around ownership, timing, risks, mitigation, and concrete unblock actions.";
        }

        return (userRole, difficultyProfile) switch
        {
            (ParticipantRole.Developer, CommunicationDifficultyProfile.TechnicalDiscussion) => "Favor practical delivery language: implementation details, tradeoffs, risks, and requests for review or support.",
            (ParticipantRole.QA, _) => "Favor quality-focused language: test coverage, defects, risk areas, and validation needs.",
            (ParticipantRole.ProductOwner, _) => "Favor prioritization and requirement-alignment language: scope, value, acceptance criteria, and stakeholder impact.",
            (ParticipantRole.DevOpsEngineer, _) => "Favor operations language: deployment, reliability, observability, incidents, and environment readiness.",
            (ParticipantRole.TechnicalLead, _) => "Favor technical leadership language: architecture decisions, cross-team alignment, risks, and mentoring guidance.",
            _ => "Keep the hints aligned with the user's role and the current conversation context."
        };
    }

    private static string GetDifficultyGuidance(CommunicationDifficultyProfile difficultyProfile) => difficultyProfile switch
    {
        CommunicationDifficultyProfile.BasicSpokenEnglish => "Basic spoken English with short, direct meeting phrases.",
        CommunicationDifficultyProfile.TechnicalDiscussion => "Technical discussion English with practical engineering vocabulary.",
        CommunicationDifficultyProfile.RequirementDiscussion => "Requirement discussion English with precise scope and acceptance-criteria language.",
        CommunicationDifficultyProfile.FormalMeeting => "Formal meeting English with structured, polished phrasing.",
        _ => "Clear professional English."
    };

    private static ConversationResponse ParseConversationResponse(string responseText, string userMessage)
    {
        var meetingResponse = ExtractBetween(responseText, "[MEETING_RESPONSE]", "[/MEETING_RESPONSE]")?.Trim()
            ?? responseText;

        string? grammar = null;
        string? vocabulary = null;
        string? betterWording = null;

        if (!string.IsNullOrWhiteSpace(userMessage))
        {
            var feedbackSection = ExtractBetween(responseText, "[COACHING_FEEDBACK]", "[/COACHING_FEEDBACK]");
            if (feedbackSection is not null)
            {
                grammar = ExtractLine(feedbackSection, "Grammar:");
                vocabulary = ExtractLine(feedbackSection, "Vocabulary:");
                betterWording = ExtractLine(feedbackSection, "Better wording:");
            }
        }

        return new ConversationResponse(meetingResponse, grammar, vocabulary, betterWording);
    }

    private static string? ExtractBetween(string text, string start, string end)
    {
        var startIdx = text.IndexOf(start, StringComparison.OrdinalIgnoreCase);
        if (startIdx < 0) return null;
        startIdx += start.Length;
        var endIdx = text.IndexOf(end, startIdx, StringComparison.OrdinalIgnoreCase);
        return endIdx < 0 ? text[startIdx..] : text[startIdx..endIdx];
    }

    private static string? ExtractLine(string text, string prefix)
    {
        var lines = text.Split('\n');
        var line = lines.FirstOrDefault(l => l.TrimStart().StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        return line is null ? null : line[(line.IndexOf(prefix, StringComparison.OrdinalIgnoreCase) + prefix.Length)..].Trim();
    }

    private static string GetDefaultBaseUrl(string provider) => provider switch
    {
        "qwen" or "tongyi" => "https://dashscope.aliyuncs.com/compatible-mode/v1",
        "deepseek" => "https://api.deepseek.com/v1",
        "openai" => "", // empty = use SDK default
        _ => ""
    };

    private static string GetDefaultModel(string provider) => provider switch
    {
        "qwen" or "tongyi" => "qwen-plus",
        "deepseek" => "deepseek-chat",
        "openai" => "gpt-4o",
        _ => "gpt-4o"
    };
}
