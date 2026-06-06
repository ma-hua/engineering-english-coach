using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.AIExamples.Commands;

public record GenerateExamplesCommand(int WordId, bool Regenerate = false) : IRequest<IReadOnlyList<AIExampleDto>>;

public sealed class GenerateExamplesCommandHandler : IRequestHandler<GenerateExamplesCommand, IReadOnlyList<AIExampleDto>>
{
    private readonly IWordRepository _wordRepository;
    private readonly IAIExampleRepository _exampleRepository;
    private readonly IAIService _aiService;

    public GenerateExamplesCommandHandler(
        IWordRepository wordRepository,
        IAIExampleRepository exampleRepository,
        IAIService aiService)
    {
        _wordRepository = wordRepository;
        _exampleRepository = exampleRepository;
        _aiService = aiService;
    }

    public async Task<IReadOnlyList<AIExampleDto>> Handle(GenerateExamplesCommand request, CancellationToken cancellationToken)
    {
        var word = await _wordRepository.GetByIdAsync(request.WordId, cancellationToken)
            ?? throw new KeyNotFoundException($"Word with id {request.WordId} not found.");

        // Always deactivate existing examples first to prevent duplicates
        await _exampleRepository.DeactivateByWordIdAsync(request.WordId, cancellationToken);

        var contexts = Enum.GetValues<AIExampleContext>().ToList();
        var generated = await _aiService.GenerateExamplesAsync(word.Term, word.Meaning, contexts, cancellationToken);

        var newExamples = new List<AIExample>();
        foreach (var (context, sentence) in generated)
        {
            if (!string.IsNullOrWhiteSpace(sentence))
                newExamples.Add(AIExample.Create(request.WordId, context, sentence));
        }

        await _exampleRepository.AddRangeAsync(newExamples, cancellationToken);

        return newExamples
            .Select(e => new AIExampleDto(e.Id, e.Context, e.Context.ToString(), e.Sentence))
            .ToList()
            .AsReadOnly();
    }
}
