using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;

public record ImportWordsFromCsvCommand(IEnumerable<ImportWordRow> Rows) : IRequest<ImportResult>;

public sealed class ImportWordsFromCsvCommandHandler : IRequestHandler<ImportWordsFromCsvCommand, ImportResult>
{
    private readonly IWordRepository _wordRepository;

    public ImportWordsFromCsvCommandHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task<ImportResult> Handle(ImportWordsFromCsvCommand request, CancellationToken cancellationToken)
    {
        var imported = 0;
        var errors = new List<string>();
        var wordsToAdd = new List<Word>();

        foreach (var (row, index) in request.Rows.Select((r, i) => (r, i + 1)))
        {
            if (string.IsNullOrWhiteSpace(row.Term) || string.IsNullOrWhiteSpace(row.Meaning))
            {
                errors.Add($"Row {index}: Term and Meaning are required.");
                continue;
            }

            if (!Enum.TryParse<WordCategory>(row.Category, ignoreCase: true, out var category))
            {
                errors.Add($"Row {index}: Invalid category '{row.Category}'. Valid values: {string.Join(", ", Enum.GetNames<WordCategory>())}");
                continue;
            }

            if (!Enum.TryParse<WordDifficulty>(row.Difficulty, ignoreCase: true, out var difficulty))
            {
                errors.Add($"Row {index}: Invalid difficulty '{row.Difficulty}'. Valid values: {string.Join(", ", Enum.GetNames<WordDifficulty>())}");
                continue;
            }

            var word = Word.Create(row.Term, row.Meaning, category, difficulty, row.Source, row.Notes, row.ChineseMeaning);

            if (!string.IsNullOrWhiteSpace(row.Tags))
            {
                var tags = row.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                word.SetTags(tags);
            }

            wordsToAdd.Add(word);
            imported++;
        }

        if (wordsToAdd.Count > 0)
            await _wordRepository.AddRangeAsync(wordsToAdd, cancellationToken);

        return new ImportResult(imported, errors.Count, errors.AsReadOnly());
    }
}
