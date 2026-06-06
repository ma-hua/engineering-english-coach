using EngineeringEnglishCoach.Domain.Entities;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IWordReviewRepository
{
    Task<WordReview?> GetLatestByWordIdAsync(int wordId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Word>> GetWordsDueForReviewAsync(DateTime asOf, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WordReview>> GetReviewHistoryAsync(int wordId, CancellationToken cancellationToken = default);
    Task<WordReview> AddAsync(WordReview review, CancellationToken cancellationToken = default);
    Task<int> GetTotalReviewedTodayAsync(CancellationToken cancellationToken = default);
}
