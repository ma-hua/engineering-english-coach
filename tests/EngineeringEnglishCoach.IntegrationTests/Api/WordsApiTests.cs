using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.IntegrationTests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace EngineeringEnglishCoach.IntegrationTests.Api;

public class WordsApiTests : IClassFixture<WebAppFactory>
{
    private readonly HttpClient _client;

    public WordsApiTests(WebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWords_EmptyDatabase_ReturnsEmptyList()
    {
        var response = await _client.GetAsync("/api/words");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var words = await response.Content.ReadFromJsonAsync<List<WordDto>>();
        words.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateWord_ValidRequest_Returns201Created()
    {
        var request = new CreateWordRequest(
            "sprint",
            "A time-boxed iteration",
            WordCategory.Scrum,
            WordDifficulty.Beginner,
            null,
            null,
            null,
            new[] { "scrum" });

        var response = await _client.PostAsJsonAsync("/api/words", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<WordDto>();
        created.Should().NotBeNull();
        created!.Term.Should().Be("sprint");
        created.Category.Should().Be(WordCategory.Scrum);
    }

    [Fact]
    public async Task CreateWord_EmptyTerm_Returns400BadRequest()
    {
        var request = new CreateWordRequest(
            "",
            "Some meaning",
            WordCategory.Scrum,
            WordDifficulty.Beginner,
            null,
            null,
            null,
            null);

        var response = await _client.PostAsJsonAsync("/api/words", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetWord_NonExistentId_Returns404NotFound()
    {
        var response = await _client.GetAsync("/api/words/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateThenGetWord_ReturnsCorrectWord()
    {
        // Create
        var request = new CreateWordRequest(
            "kanban",
            "A visual workflow management method",
            WordCategory.Agile,
            WordDifficulty.Intermediate,
            null,
            null,
            null,
            null);

        var createResponse = await _client.PostAsJsonAsync("/api/words", request);
        var created = await createResponse.Content.ReadFromJsonAsync<WordDto>();

        // Get
        var getResponse = await _client.GetAsync($"/api/words/{created!.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await getResponse.Content.ReadFromJsonAsync<WordDto>();

        fetched!.Term.Should().Be("kanban");
        fetched.Meaning.Should().Be("A visual workflow management method");
    }

    [Fact]
    public async Task DeleteWord_ExistingWord_Returns204NoContent()
    {
        // Create first
        var request = new CreateWordRequest(
            "retrospective",
            "A Scrum ceremony to reflect and improve",
            WordCategory.Scrum,
            WordDifficulty.Intermediate,
            null,
            null,
            null,
            null);

        var createResponse = await _client.PostAsJsonAsync("/api/words", request);
        var created = await createResponse.Content.ReadFromJsonAsync<WordDto>();

        // Delete
        var deleteResponse = await _client.DeleteAsync($"/api/words/{created!.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's gone
        var getResponse = await _client.GetAsync($"/api/words/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
