using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;

namespace EngineeringEnglishCoach.Application.SpacedRepetition;

/// <summary>
/// SuperMemo 2 (SM-2) spaced repetition algorithm.
/// Maps Know=5, Unsure=3, DontKnow=0 to the SM-2 grade scale.
/// </summary>
public sealed class SM2Algorithm : ISpacedRepetitionAlgorithm
{
    private const double InitialEasinessFactor = 2.5;
    private const double MinEasinessFactor = 1.3;

    public ReviewSchedule Calculate(
        ReviewResult result,
        int repetitions,
        double easinessFactor,
        int currentInterval)
    {
        int grade = MapResultToGrade(result);

        int newRepetitions;
        int newInterval;
        double newEF;

        if (grade >= 3)
        {
            newRepetitions = repetitions + 1;
            newInterval = newRepetitions switch
            {
                1 => 1,
                2 => 6,
                _ => (int)Math.Round(currentInterval * easinessFactor)
            };
        }
        else
        {
            // Failed — reset but keep EF history
            newRepetitions = 0;
            newInterval = 1;
        }

        // Update easiness factor
        newEF = easinessFactor + (0.1 - (5 - grade) * (0.08 + (5 - grade) * 0.02));
        newEF = Math.Max(MinEasinessFactor, newEF);

        var nextReviewDate = DateTime.UtcNow.Date.AddDays(newInterval);

        return new ReviewSchedule(newInterval, newEF, newRepetitions, nextReviewDate);
    }

    private static int MapResultToGrade(ReviewResult result) => result switch
    {
        ReviewResult.Know => 5,
        ReviewResult.Unsure => 3,
        ReviewResult.DontKnow => 0,
        _ => 0
    };

    public static double GetInitialEasinessFactor() => InitialEasinessFactor;
}
