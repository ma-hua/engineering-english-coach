using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Application.Features.Review.DTOs;

public record ReviewWordDto(
    int WordId,
    string Term,
    string Meaning,
    string? ChineseMeaning,
    string CategoryName,
    string DifficultyName,
    IReadOnlyList<string> Tags,
    IReadOnlyList<AIExampleDto> AIExamples,
    int ReviewCount,
    DateTime? LastReviewedAt);

public record AIExampleDto(int Id, AIExampleContext Context, string ContextName, string Sentence);

public record SubmitReviewRequest(int WordId, ReviewResult Result);

public record SubmitReviewResponse(
    int WordId,
    ReviewResult Result,
    int NextInterval,
    DateTime NextReviewDate,
    bool AddedToWrongWordNotebook);

public record ReviewSessionSummaryDto(
    int TotalReviewed,
    int KnowCount,
    int UnsureCount,
    int DontKnowCount,
    DateTime SessionDate);
