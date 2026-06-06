using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.AIExamples.Commands;

public record DeleteExampleCommand(int ExampleId) : IRequest<bool>;

public sealed class DeleteExampleCommandHandler : IRequestHandler<DeleteExampleCommand, bool>
{
    private readonly IAIExampleRepository _exampleRepository;

    public DeleteExampleCommandHandler(IAIExampleRepository exampleRepository)
    {
        _exampleRepository = exampleRepository;
    }

    public async Task<bool> Handle(DeleteExampleCommand request, CancellationToken cancellationToken)
    {
        var example = await _exampleRepository.GetByIdAsync(request.ExampleId, cancellationToken);
        if (example is null)
            return false;

        await _exampleRepository.DeleteAsync(request.ExampleId, cancellationToken);
        return true;
    }
}
