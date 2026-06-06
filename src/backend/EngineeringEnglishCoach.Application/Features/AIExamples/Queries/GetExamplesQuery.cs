using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.AIExamples.Queries;

public record GetExamplesQuery(int WordId) : IRequest<IReadOnlyList<AIExampleDto>>;

public sealed class GetExamplesQueryHandler : IRequestHandler<GetExamplesQuery, IReadOnlyList<AIExampleDto>>
{
    private readonly IAIExampleRepository _exampleRepository;

    public GetExamplesQueryHandler(IAIExampleRepository exampleRepository)
    {
        _exampleRepository = exampleRepository;
    }

    public async Task<IReadOnlyList<AIExampleDto>> Handle(GetExamplesQuery request, CancellationToken cancellationToken)
    {
        var examples = await _exampleRepository.GetByWordIdAsync(request.WordId, cancellationToken);

        return examples
            .Where(e => e.IsActive)
            .Select(e => new AIExampleDto(e.Id, e.Context, e.Context.ToString(), e.Sentence))
            .ToList()
            .AsReadOnly();
    }
}
