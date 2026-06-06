using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;

public record UpdateWordCommand(
    int Id,
    string Term,
    string Meaning,
    WordCategory Category,
    WordDifficulty Difficulty,
    string? Source,
    string? Notes,
    string? ChineseMeaning,
    IEnumerable<string>? Tags) : IRequest<WordDto>;

public sealed class UpdateWordCommandHandler : IRequestHandler<UpdateWordCommand, WordDto>
{
    private readonly IWordRepository _wordRepository;

    public UpdateWordCommandHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task<WordDto> Handle(UpdateWordCommand request, CancellationToken cancellationToken)
    {
        var word = await _wordRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Word with id {request.Id} not found.");

        word.Update(request.Term, request.Meaning, request.Category, request.Difficulty, request.Source, request.Notes, request.ChineseMeaning);

        if (request.Tags is not null)
            word.SetTags(request.Tags);

        await _wordRepository.UpdateAsync(word, cancellationToken);
        return WordMapper.ToDto(word);
    }
}
