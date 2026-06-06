using EngineeringEnglishCoach.Application.Features.Conversation.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.IntegrationTests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringEnglishCoach.IntegrationTests.Api;

public class ConversationHintsApiTests : IClassFixture<WebAppFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public ConversationHintsApiTests(WebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GenerateHints_ScrumMasterMeetingReport_ReturnsFacilitationHints()
    {
        var startRequest = new StartConversationRequest(
            ParticipantRole.ScrumMaster,
            ParticipantRole.Developer,
            MeetingActivityType.DailyStandup,
            CommunicationDifficultyProfile.BasicSpokenEnglish);

        var startResponse = await _client.PostAsJsonAsync("/api/conversation/start", startRequest);
        startResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var conversation = await startResponse.Content.ReadFromJsonAsync<ConversationDto>(JsonOptions);
        conversation.Should().NotBeNull();

        var hintsResponse = await _client.PostAsync($"/api/conversation/{conversation!.Id}/hints", content: null);

        hintsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var hints = await hintsResponse.Content.ReadFromJsonAsync<List<string>>();

        hints.Should().NotBeNull();
        hints.Should().Contain(hint => hint.Contains("next action", StringComparison.OrdinalIgnoreCase));
        hints.Should().Contain(hint => hint.Contains("blocked", StringComparison.OrdinalIgnoreCase));
        hints.Should().NotContain(hint => hint.Contains("Yesterday, I completed", StringComparison.OrdinalIgnoreCase));
    }
}