using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.WrongWords.Commands;

public record ResolveWrongWordCommand(int WordId) : IRequest;

public sealed class ResolveWrongWordCommandHandler : IRequestHandler<ResolveWrongWordCommand>
{
    private readonly IWrongWordRepository _wrongWordRepository;

    public ResolveWrongWordCommandHandler(IWrongWordRepository wrongWordRepository)
    {
        _wrongWordRepository = wrongWordRepository;
    }

    public async Task Handle(ResolveWrongWordCommand request, CancellationToken cancellationToken)
    {
        var entry = await _wrongWordRepository.GetByWordIdAsync(request.WordId, cancellationToken)
            ?? throw new KeyNotFoundException($"No wrong word entry found for word {request.WordId}.");

        entry.MarkResolved();
        await _wrongWordRepository.UpdateAsync(entry, cancellationToken);
    }
}
