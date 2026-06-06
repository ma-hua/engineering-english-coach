using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Review.Queries;

public record GetTodaysWordsQuery : IRequest<IReadOnlyList<ReviewWordDto>>;

public sealed class GetTodaysWordsQueryHandler : IRequestHandler<GetTodaysWordsQuery, IReadOnlyList<ReviewWordDto>>
{
    private readonly IWordReviewRepository _reviewRepository;

    public GetTodaysWordsQueryHandler(IWordReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async Task<IReadOnlyList<ReviewWordDto>> Handle(GetTodaysWordsQuery request, CancellationToken cancellationToken)
    {
        var words = await _reviewRepository.GetWordsDueForReviewAsync(DateTime.UtcNow.Date, cancellationToken);

        return words.Select(w =>
        {
            var latestReview = w.Reviews.OrderByDescending(r => r.ReviewedAt).FirstOrDefault();
            var activeExamples = w.AIExamples
                .Where(e => e.IsActive)
                .Select(e => new AIExampleDto(e.Id, e.Context, e.Context.ToString(), e.Sentence))
                .ToList();

            return new ReviewWordDto(
                WordId: w.Id,
                Term: w.Term,
                Meaning: w.Meaning,
                ChineseMeaning: w.ChineseMeaning,
                CategoryName: w.Category.ToString(),
                DifficultyName: w.Difficulty.ToString(),
                Tags: w.GetTags(),
                AIExamples: activeExamples,
                ReviewCount: w.Reviews.Count,
                LastReviewedAt: latestReview?.ReviewedAt);
        }).ToList().AsReadOnly();
    }
}
