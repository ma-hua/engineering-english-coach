using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;

public record CreateWordCommand(
    string Term,
    string Meaning,
    WordCategory Category,
    WordDifficulty Difficulty,
    string? Source,
    string? Notes,
    string? ChineseMeaning,
    IEnumerable<string>? Tags) : IRequest<WordDto>;

public sealed class CreateWordCommandHandler : IRequestHandler<CreateWordCommand, WordDto>
{
    private readonly IWordRepository _wordRepository;

    public CreateWordCommandHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task<WordDto> Handle(CreateWordCommand request, CancellationToken cancellationToken)
    {
        var word = Word.Create(
            request.Term,
            request.Meaning,
            request.Category,
            request.Difficulty,
            request.Source,
            request.Notes,
            request.ChineseMeaning);

        if (request.Tags?.Any() == true)
            word.SetTags(request.Tags);

        var created = await _wordRepository.AddAsync(word, cancellationToken);
        return WordMapper.ToDto(created);
    }
}
