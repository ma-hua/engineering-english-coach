using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using FluentAssertions;

namespace EngineeringEnglishCoach.UnitTests.Domain;

public class WordTests
{
    [Fact]
    public void Create_WithValidData_ReturnsWordWithCorrectProperties()
    {
        var word = Word.Create("sprint", "A time-boxed iteration", WordCategory.Scrum, WordDifficulty.Beginner);

        word.Term.Should().Be("sprint");
        word.Meaning.Should().Be("A time-boxed iteration");
        word.Category.Should().Be(WordCategory.Scrum);
        word.Difficulty.Should().Be(WordDifficulty.Beginner);
        word.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithNullOrEmptyTerm_ThrowsArgumentException()
    {
        var act = () => Word.Create("", "Some meaning", WordCategory.Scrum, WordDifficulty.Beginner);

        act.Should().Throw<ArgumentException>().WithMessage("*term*");
    }

    [Fact]
    public void Create_WithNullOrEmptyMeaning_ThrowsArgumentException()
    {
        var act = () => Word.Create("sprint", "", WordCategory.Scrum, WordDifficulty.Beginner);

        act.Should().Throw<ArgumentException>().WithMessage("*meaning*");
    }

    [Fact]
    public void SetTags_WithValidTags_PersistsTagsList()
    {
        var word = Word.Create("sprint", "A time-boxed iteration", WordCategory.Scrum, WordDifficulty.Beginner);

        word.SetTags(new[] { "scrum", "agile", "planning" });

        word.GetTags().Should().BeEquivalentTo(new[] { "scrum", "agile", "planning" });
    }

    [Fact]
    public void SetTags_WithNullTags_SetsEmptyList()
    {
        var word = Word.Create("sprint", "A time-boxed iteration", WordCategory.Scrum, WordDifficulty.Beginner);

        word.SetTags(Enumerable.Empty<string>());

        word.GetTags().Should().BeEmpty();
    }

    [Fact]
    public void Update_ChangesProperties()
    {
        var word = Word.Create("sprint", "A time-boxed iteration", WordCategory.Scrum, WordDifficulty.Beginner);
        var originalUpdatedAt = word.UpdatedAt;

        word.Update("Sprint", "A fixed-length iteration in Scrum", WordCategory.Agile, WordDifficulty.Intermediate, null, null);

        word.Term.Should().Be("Sprint");
        word.Category.Should().Be(WordCategory.Agile);
        word.UpdatedAt.Should().BeOnOrAfter(originalUpdatedAt);
    }
}
