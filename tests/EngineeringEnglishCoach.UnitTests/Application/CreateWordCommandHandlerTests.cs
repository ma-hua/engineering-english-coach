using EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;
using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EngineeringEnglishCoach.UnitTests.Application;

public class CreateWordCommandHandlerTests
{
    private readonly Mock<IWordRepository> _wordRepoMock = new();

    [Fact]
    public async Task Handle_ValidCommand_AddsWordAndReturnsDto()
    {
        // Arrange
        var command = new CreateWordCommand(
            Term: "velocity",
            Meaning: "Work completed per sprint in story points",
            Category: WordCategory.Scrum,
            Difficulty: WordDifficulty.Beginner,
            Source: null,
            Notes: null,
            ChineseMeaning: null,
            Tags: new[] { "scrum", "metrics" });

        _wordRepoMock.Setup(r => r.AddAsync(It.IsAny<Word>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Word w, CancellationToken _) => w);

        var handler = new CreateWordCommandHandler(_wordRepoMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Term.Should().Be("velocity");
        result.Meaning.Should().Be("Work completed per sprint in story points");
        result.Category.Should().Be(WordCategory.Scrum);
        result.Tags.Should().Contain("scrum").And.Contain("metrics");

        _wordRepoMock.Verify(r => r.AddAsync(It.IsAny<Word>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidCommand_WithoutTags_SetsEmptyTagList()
    {
        var command = new CreateWordCommand("impediment", "A blocker", WordCategory.Scrum, WordDifficulty.Intermediate, null, null, null, null);

        _wordRepoMock.Setup(r => r.AddAsync(It.IsAny<Word>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Word w, CancellationToken _) => w);

        var handler = new CreateWordCommandHandler(_wordRepoMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Tags.Should().BeEmpty();
    }
}
