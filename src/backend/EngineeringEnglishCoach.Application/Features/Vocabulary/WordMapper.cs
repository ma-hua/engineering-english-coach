using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Entities;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary;

internal static class WordMapper
{
    public static WordDto ToDto(Word word)
    {
        var latestReview = word.Reviews.OrderByDescending(r => r.ReviewedAt).FirstOrDefault();

        return new WordDto(
            Id: word.Id,
            Term: word.Term,
            Meaning: word.Meaning,
            ChineseMeaning: word.ChineseMeaning,
            Category: word.Category,
            CategoryName: word.Category.ToString(),
            Difficulty: word.Difficulty,
            DifficultyName: word.Difficulty.ToString(),
            Source: word.Source,
            Notes: word.Notes,
            Tags: word.GetTags(),
            CreatedAt: word.CreatedAt,
            UpdatedAt: word.UpdatedAt,
            NextReviewDate: latestReview?.NextReviewDate,
            ReviewCount: word.Reviews.Count,
            HasAIExamples: word.AIExamples.Any(e => e.IsActive));
    }
}
