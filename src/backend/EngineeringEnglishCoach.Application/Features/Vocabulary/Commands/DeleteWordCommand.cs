using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;

public record DeleteWordCommand(int Id) : IRequest;

public sealed class DeleteWordCommandHandler : IRequestHandler<DeleteWordCommand>
{
    private readonly IWordRepository _wordRepository;

    public DeleteWordCommandHandler(IWordRepository wordRepository)
    {
        _wordRepository = wordRepository;
    }

    public async Task Handle(DeleteWordCommand request, CancellationToken cancellationToken)
    {
        if (!await _wordRepository.ExistsAsync(request.Id, cancellationToken))
            throw new KeyNotFoundException($"Word with id {request.Id} not found.");

        await _wordRepository.DeleteAsync(request.Id, cancellationToken);
    }
}
