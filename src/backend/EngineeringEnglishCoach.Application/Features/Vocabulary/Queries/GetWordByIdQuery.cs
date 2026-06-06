using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Queries;

public record GetWordByIdQuery(int Id) : IRequest<WordDto>;

public sealed class GetWordByIdQueryHandler : IRequestHandler<GetWordByIdQuery, WordDto>
{
    private readonly IWordRepository _wordRepository;

    public GetWordByIdQueryHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task<WordDto> Handle(GetWordByIdQuery request, CancellationToken cancellationToken)
    {
        var word = await _wordRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Word with id {request.Id} not found.");

        return WordMapper.ToDto(word);
    }
}
