using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Application.Features.Phrases.DTOs;

public record PhraseDto(
    int Id,
    string Text,
    string Meaning,
    string Explanation,
    IReadOnlyList<string> Examples,
    WordCategory Category,
    string CategoryName,
    IReadOnlyList<PhraseAIExampleDto> AIExamples);

public record PhraseAIExampleDto(string ContextName, string Sentence);
