using EngineeringEnglishCoach.Application.Features.Phrases.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Phrases.Queries;

public record GetPhrasesQuery(string? Search, WordCategory? Category) : IRequest<IReadOnlyList<PhraseDto>>;

public sealed class GetPhrasesQueryHandler : IRequestHandler<GetPhrasesQuery, IReadOnlyList<PhraseDto>>
{
    private readonly IPhraseRepository _phraseRepository;

    public GetPhrasesQueryHandler(IPhraseRepository phraseRepository)
    {
        _phraseRepository = phraseRepository;
    }

    public async Task<IReadOnlyList<PhraseDto>> Handle(GetPhrasesQuery request, CancellationToken cancellationToken)
    {
        var phrases = string.IsNullOrWhiteSpace(request.Search)
            ? await _phraseRepository.GetAllAsync(cancellationToken)
            : await _phraseRepository.SearchAsync(request.Search, cancellationToken);

        if (request.Category.HasValue)
            phrases = phrases.Where(p => p.Category == request.Category.Value).ToList();

        return phrases.Select(p => new PhraseDto(
            p.Id,
            p.Text,
            p.Meaning,
            p.Explanation,
            p.GetExamples(),
            p.Category,
            p.Category.ToString(),
            p.AIExamples
                .Where(e => e.IsActive)
                .Select(e => new PhraseAIExampleDto(e.Context.ToString(), e.Sentence))
                .ToList()
                .AsReadOnly()))
            .ToList()
            .AsReadOnly();
    }
}
