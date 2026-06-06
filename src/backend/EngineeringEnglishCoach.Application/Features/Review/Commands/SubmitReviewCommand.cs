using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using EngineeringEnglishCoach.Application.SpacedRepetition;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Review.Commands;

public record SubmitReviewCommand(int WordId, ReviewResult Result) : IRequest<SubmitReviewResponse>;

public sealed class SubmitReviewCommandHandler : IRequestHandler<SubmitReviewCommand, SubmitReviewResponse>
{
    private readonly IWordRepository _wordRepository;
    private readonly IWordReviewRepository _reviewRepository;
    private readonly IWrongWordRepository _wrongWordRepository;
    private readonly ISpacedRepetitionAlgorithm _algorithm;

    public SubmitReviewCommandHandler(
        IWordRepository wordRepository,
        IWordReviewRepository reviewRepository,
        IWrongWordRepository wrongWordRepository,
        ISpacedRepetitionAlgorithm algorithm)
    {
        _wordRepository = wordRepository;
        _reviewRepository = reviewRepository;
        _wrongWordRepository = wrongWordRepository;
        _algorithm = algorithm;
    }

    public async Task<SubmitReviewResponse> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        if (!await _wordRepository.ExistsAsync(request.WordId, cancellationToken))
            throw new KeyNotFoundException($"Word with id {request.WordId} not found.");

        var latestReview = await _reviewRepository.GetLatestByWordIdAsync(request.WordId, cancellationToken);

        // Load current SM-2 state from last review, or use defaults for first review
        var currentRepetitions = latestReview?.Repetitions ?? 0;
        var currentEF = latestReview?.EasinessFactor ?? SM2Algorithm.GetInitialEasinessFactor();
        var currentInterval = latestReview?.Interval ?? 0;

        var schedule = _algorithm.Calculate(request.Result, currentRepetitions, currentEF, currentInterval);

        var review = WordReview.Create(
            request.WordId,
            request.Result,
            schedule.EasinessFactor,
            schedule.NextInterval,
            schedule.Repetitions,
            schedule.NextReviewDate);

        await _reviewRepository.AddAsync(review, cancellationToken);

        // Handle wrong word notebook
        var addedToNotebook = false;
        if (request.Result == ReviewResult.DontKnow)
        {
            var existing = await _wrongWordRepository.GetByWordIdAsync(request.WordId, cancellationToken);
            if (existing is null)
            {
                var entry = WrongWordEntry.Create(request.WordId);
                await _wrongWordRepository.AddAsync(entry, cancellationToken);
            }
            else
            {
                existing.RecordFailure();
                await _wrongWordRepository.UpdateAsync(existing, cancellationToken);
            }
            addedToNotebook = true;
        }

        return new SubmitReviewResponse(
            request.WordId,
            request.Result,
            schedule.NextInterval,
            schedule.NextReviewDate,
            addedToNotebook);
    }
}
