using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.WrongWords.Queries;

public record GetWrongWordsQuery : IRequest<IReadOnlyList<WrongWordDto>>;

public record WrongWordDto(
    int EntryId,
    int WordId,
    string Term,
    string Meaning,
    string CategoryName,
    int FailureCount,
    DateTime LastFailedAt,
    bool IsResolved);

public sealed class GetWrongWordsQueryHandler : IRequestHandler<GetWrongWordsQuery, IReadOnlyList<WrongWordDto>>
{
    private readonly IWrongWordRepository _wrongWordRepository;

    public GetWrongWordsQueryHandler(IWrongWordRepository wrongWordRepository)
    {
        _wrongWordRepository = wrongWordRepository;
    }

    public async Task<IReadOnlyList<WrongWordDto>> Handle(GetWrongWordsQuery request, CancellationToken cancellationToken)
    {
        var entries = await _wrongWordRepository.GetUnresolvedAsync(cancellationToken);

        return entries.Select(e => new WrongWordDto(
            EntryId: e.Id,
            WordId: e.WordId,
            Term: e.Word.Term,
            Meaning: e.Word.Meaning,
            CategoryName: e.Word.Category.ToString(),
            FailureCount: e.FailureCount,
            LastFailedAt: e.LastFailedAt,
            IsResolved: e.IsResolved))
            .OrderByDescending(e => e.FailureCount)
            .ToList()
            .AsReadOnly();
    }
}
