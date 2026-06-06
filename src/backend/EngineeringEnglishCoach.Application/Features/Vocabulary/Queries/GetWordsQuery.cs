using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Queries;

public record GetWordsQuery(
    string? Search,
    WordCategory? Category,
    WordDifficulty? Difficulty) : IRequest<IReadOnlyList<WordDto>>;

public sealed class GetWordsQueryHandler : IRequestHandler<GetWordsQuery, IReadOnlyList<WordDto>>
{
    private readonly IWordRepository _wordRepository;

    public GetWordsQueryHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task<IReadOnlyList<WordDto>> Handle(GetWordsQuery request, CancellationToken cancellationToken)
    {
        var words = string.IsNullOrWhiteSpace(request.Search)
            ? await _wordRepository.GetAllAsync(cancellationToken)
            : await _wordRepository.SearchAsync(request.Search, cancellationToken);

        if (request.Category.HasValue)
            words = words.Where(w => w.Category == request.Category.Value).ToList();

        if (request.Difficulty.HasValue)
            words = words.Where(w => w.Difficulty == request.Difficulty.Value).ToList();

        return words.Select(WordMapper.ToDto).ToList().AsReadOnly();
    }
}
