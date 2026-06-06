using EngineeringEnglishCoach.Application.SpacedRepetition;
using EngineeringEnglishCoach.Domain.Enums;
using FluentAssertions;

namespace EngineeringEnglishCoach.UnitTests.Application;

public class SM2AlgorithmTests
{
    private readonly SM2Algorithm _algorithm = new();

    [Fact]
    public void Calculate_FirstReview_Know_ReturnsIntervalOf1()
    {
        var result = _algorithm.Calculate(ReviewResult.Know, 0, SM2Algorithm.GetInitialEasinessFactor(), 0);

        result.NextInterval.Should().Be(1);
        result.Repetitions.Should().Be(1);
    }

    [Fact]
    public void Calculate_SecondReview_Know_ReturnsIntervalOf6()
    {
        var result = _algorithm.Calculate(ReviewResult.Know, 1, SM2Algorithm.GetInitialEasinessFactor(), 1);

        result.NextInterval.Should().Be(6);
        result.Repetitions.Should().Be(2);
    }

    [Fact]
    public void Calculate_ThirdReview_Know_UsesEasinessFactorForInterval()
    {
        var ef = SM2Algorithm.GetInitialEasinessFactor(); // 2.5
        var result = _algorithm.Calculate(ReviewResult.Know, 2, ef, 6);

        // interval = round(6 * 2.5) = 15
        result.NextInterval.Should().Be(15);
        result.Repetitions.Should().Be(3);
    }

    [Fact]
    public void Calculate_DontKnow_ResetsRepetitionsAndInterval()
    {
        // After several successful reviews
        var result = _algorithm.Calculate(ReviewResult.DontKnow, 5, 2.5, 15);

        result.NextInterval.Should().Be(1);
        result.Repetitions.Should().Be(0);
    }

    [Fact]
    public void Calculate_Unsure_MapsToGrade3_KeepsRepetitions()
    {
        var result = _algorithm.Calculate(ReviewResult.Unsure, 1, SM2Algorithm.GetInitialEasinessFactor(), 1);

        // Grade 3 → keep going (don't reset), interval = 6 for rep 2
        result.NextInterval.Should().Be(6);
        result.Repetitions.Should().Be(2);
    }

    [Fact]
    public void Calculate_EasinessFactor_NeverDropsBelowMinimum()
    {
        // Apply many "Don't Know" results to drive EF down
        double ef = SM2Algorithm.GetInitialEasinessFactor();
        for (int i = 0; i < 20; i++)
        {
            var result = _algorithm.Calculate(ReviewResult.DontKnow, 0, ef, 0);
            ef = result.EasinessFactor;
        }

        ef.Should().BeGreaterOrEqualTo(1.3);
    }

    [Fact]
    public void Calculate_Know_IncreasesEasinessFactorCorrectly()
    {
        var ef = SM2Algorithm.GetInitialEasinessFactor(); // 2.5
        var result = _algorithm.Calculate(ReviewResult.Know, 1, ef, 1); // grade = 5

        // EF = ef + (0.1 - (5-5) * (0.08 + (5-5)*0.02)) = ef + 0.1
        result.EasinessFactor.Should().BeApproximately(ef + 0.1, 0.001);
    }

    [Fact]
    public void Calculate_NextReviewDate_IsInFuture()
    {
        var result = _algorithm.Calculate(ReviewResult.Know, 0, SM2Algorithm.GetInitialEasinessFactor(), 0);

        result.NextReviewDate.Should().BeOnOrAfter(DateTime.UtcNow.Date.AddDays(1));
    }
}
