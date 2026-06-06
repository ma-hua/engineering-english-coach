using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Entities;

public class WordReview
{
    public int Id { get; private set; }
    public int WordId { get; private set; }
    public ReviewResult Result { get; private set; }
    public DateTime ReviewedAt { get; private set; }

    // SM-2 algorithm state
    public double EasinessFactor { get; private set; }
    public int Interval { get; private set; }         // days until next review
    public int Repetitions { get; private set; }      // consecutive successful reviews
    public DateTime NextReviewDate { get; private set; }

    public Word Word { get; private set; } = null!;

    // EF Core constructor
    private WordReview() { }

    public static WordReview Create(
        int wordId,
        ReviewResult result,
        double easinessFactor,
        int interval,
        int repetitions,
        DateTime nextReviewDate)
    {
        return new WordReview
        {
            WordId = wordId,
            Result = result,
            ReviewedAt = DateTime.UtcNow,
            EasinessFactor = easinessFactor,
            Interval = interval,
            Repetitions = repetitions,
            NextReviewDate = nextReviewDate
        };
    }
}
