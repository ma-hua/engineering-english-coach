using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data.Repositories;

public sealed class WordReviewRepository : IWordReviewRepository
{
    private readonly AppDbContext _context;

    public WordReviewRepository(AppDbContext context) => _context = context;

    public async Task<WordReview?> GetLatestByWordIdAsync(int wordId, CancellationToken cancellationToken = default)
        => await _context.WordReviews
            .Where(r => r.WordId == wordId)
            .OrderByDescending(r => r.ReviewedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Word>> GetWordsDueForReviewAsync(DateTime asOf, CancellationToken cancellationToken = default)
    {
        // Words never reviewed (no review record) are always due
        var reviewedWordIds = await _context.WordReviews
            .Select(r => r.WordId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var latestReviewByWord = await _context.WordReviews
            .GroupBy(r => r.WordId)
            .Select(g => new { WordId = g.Key, MaxReviewedAt = g.Max(r => r.ReviewedAt) })
            .ToListAsync(cancellationToken);

        var wordsDueBySchedule = new List<int>();
        foreach (var group in latestReviewByWord)
        {
            var latestReview = await _context.WordReviews
                .Where(r => r.WordId == group.WordId && r.ReviewedAt == group.MaxReviewedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestReview is not null && latestReview.NextReviewDate.Date <= asOf.Date)
                wordsDueBySchedule.Add(group.WordId);
        }

        var neverReviewedWords = await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .Where(w => !reviewedWordIds.Contains(w.Id))
            .ToListAsync(cancellationToken);

        var scheduledDueWords = await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .Where(w => wordsDueBySchedule.Contains(w.Id))
            .ToListAsync(cancellationToken);

        return neverReviewedWords.Concat(scheduledDueWords).ToList();
    }

    public async Task<IReadOnlyList<WordReview>> GetReviewHistoryAsync(int wordId, CancellationToken cancellationToken = default)
        => await _context.WordReviews
            .Where(r => r.WordId == wordId)
            .OrderByDescending(r => r.ReviewedAt)
            .ToListAsync(cancellationToken);

    public async Task<WordReview> AddAsync(WordReview review, CancellationToken cancellationToken = default)
    {
        _context.WordReviews.Add(review);
        await _context.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task<int> GetTotalReviewedTodayAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        return await _context.WordReviews
            .CountAsync(r => r.ReviewedAt.Date == today, cancellationToken);
    }
}
