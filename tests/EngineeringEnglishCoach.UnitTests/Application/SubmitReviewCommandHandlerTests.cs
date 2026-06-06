using EngineeringEnglishCoach.Application.Features.Review.Commands;
using EngineeringEnglishCoach.Application.SpacedRepetition;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EngineeringEnglishCoach.UnitTests.Application;

public class SubmitReviewCommandHandlerTests
{
    private readonly Mock<IWordRepository> _wordRepoMock = new();
    private readonly Mock<IWordReviewRepository> _reviewRepoMock = new();
    private readonly Mock<IWrongWordRepository> _wrongWordRepoMock = new();
    private readonly SM2Algorithm _algorithm = new();

    private SubmitReviewCommandHandler CreateHandler() =>
        new(_wordRepoMock.Object, _reviewRepoMock.Object, _wrongWordRepoMock.Object, _algorithm);

    [Fact]
    public async Task Handle_Know_CreatesReviewAndSchedulesNextDate()
    {
        // Arrange
        var word = Word.Create("velocity", "Work per sprint", WordCategory.Scrum, WordDifficulty.Beginner);

        _wordRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(word);
        _reviewRepoMock.Setup(r => r.GetLatestByWordIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((WordReview?)null);
        _reviewRepoMock.Setup(r => r.AddAsync(It.IsAny<WordReview>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WordReview review, CancellationToken _) => review);
        _wrongWordRepoMock.Setup(r => r.GetByWordIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((WrongWordEntry?)null);

        var handler = CreateHandler();
        var command = new SubmitReviewCommand(1, ReviewResult.Know);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.WordId.Should().Be(1);
        result.NextInterval.Should().Be(1); // First review = 1 day
        result.NextReviewDate.Should().BeOnOrAfter(DateTime.UtcNow.Date.AddDays(1));

        _reviewRepoMock.Verify(r => r.AddAsync(It.IsAny<WordReview>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DontKnow_AddsWordToWrongWordNotebook()
    {
        // Arrange
        var word = Word.Create("kanban", "A visual workflow method", WordCategory.Agile, WordDifficulty.Intermediate);

        _wordRepoMock.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(word);
        _reviewRepoMock.Setup(r => r.GetLatestByWordIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync((WordReview?)null);
        _reviewRepoMock.Setup(r => r.AddAsync(It.IsAny<WordReview>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WordReview review, CancellationToken _) => review);
        _wrongWordRepoMock.Setup(r => r.GetByWordIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync((WrongWordEntry?)null);
        _wrongWordRepoMock.Setup(r => r.AddAsync(It.IsAny<WrongWordEntry>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WrongWordEntry entry, CancellationToken _) => entry);

        var handler = CreateHandler();
        var command = new SubmitReviewCommand(2, ReviewResult.DontKnow);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert — wrong word entry should be added
        _wrongWordRepoMock.Verify(r => r.AddAsync(It.IsAny<WrongWordEntry>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DontKnow_ExistingEntry_IncrementsFailureCount()
    {
        var word = Word.Create("backlog", "Prioritised list of work items", WordCategory.Scrum, WordDifficulty.Beginner);
        var existingEntry = WrongWordEntry.Create(3);
        existingEntry.RecordFailure(); // Already 1 failure

        _wordRepoMock.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(word);
        _reviewRepoMock.Setup(r => r.GetLatestByWordIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync((WordReview?)null);
        _reviewRepoMock.Setup(r => r.AddAsync(It.IsAny<WordReview>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WordReview review, CancellationToken _) => review);
        _wrongWordRepoMock.Setup(r => r.GetByWordIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(existingEntry);
        _wrongWordRepoMock.Setup(r => r.UpdateAsync(It.IsAny<WrongWordEntry>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = CreateHandler();
        var command = new SubmitReviewCommand(3, ReviewResult.DontKnow);

        await handler.Handle(command, CancellationToken.None);

        existingEntry.FailureCount.Should().Be(3); // Was 2 (initial + 1 manual), now 3
        _wrongWordRepoMock.Verify(r => r.UpdateAsync(It.IsAny<WrongWordEntry>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WordNotFound_ThrowsKeyNotFoundException()
    {
        _wordRepoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Word?)null);

        var handler = CreateHandler();
        var act = async () => await handler.Handle(new SubmitReviewCommand(999, ReviewResult.Know), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
