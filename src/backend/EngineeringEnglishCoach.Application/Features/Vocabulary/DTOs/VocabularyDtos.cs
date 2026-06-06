using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;

public record WordDto(
    int Id,
    string Term,
    string Meaning,
    string? ChineseMeaning,
    WordCategory Category,
    string CategoryName,
    WordDifficulty Difficulty,
    string DifficultyName,
    string? Source,
    string? Notes,
    IReadOnlyList<string> Tags,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? NextReviewDate,
    int ReviewCount,
    bool HasAIExamples);

public record CreateWordRequest(
    string Term,
    string Meaning,
    WordCategory Category,
    WordDifficulty Difficulty,
    string? Source,
    string? Notes,
    string? ChineseMeaning,
    IEnumerable<string>? Tags);

public record UpdateWordRequest(
    string Term,
    string Meaning,
    WordCategory Category,
    WordDifficulty Difficulty,
    string? Source,
    string? Notes,
    string? ChineseMeaning,
    IEnumerable<string>? Tags);

public record WordListRequest(
    string? Search,
    WordCategory? Category,
    WordDifficulty? Difficulty,
    int Page = 1,
    int PageSize = 20);

public record ImportWordRow(
    string Term,
    string Meaning,
    string Category,
    string Difficulty,
    string? Source,
    string? Notes,
    string? Tags,
    string? ChineseMeaning);

public record ImportResult(int Imported, int Failed, IReadOnlyList<string> Errors);
