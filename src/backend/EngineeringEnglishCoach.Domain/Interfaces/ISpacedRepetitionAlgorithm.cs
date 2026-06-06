using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface ISpacedRepetitionAlgorithm
{
    ReviewSchedule Calculate(
        ReviewResult result,
        int repetitions,
        double easinessFactor,
        int currentInterval);
}

public record ReviewSchedule(
    int NextInterval,
    double EasinessFactor,
    int Repetitions,
    DateTime NextReviewDate);
