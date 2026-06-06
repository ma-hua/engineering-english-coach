using EngineeringEnglishCoach.Application.Features.Conversation.Commands;
using EngineeringEnglishCoach.Application.Features.Conversation.DTOs;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;

namespace EngineeringEnglishCoach.Application.Features.Conversation.Queries;

public record GetConversationQuery(int Id) : IRequest<ConversationDto>;

public sealed class GetConversationQueryHandler : IRequestHandler<GetConversationQuery, ConversationDto>
{
    private readonly IConversationRepository _conversationRepository;

    public GetConversationQueryHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<ConversationDto> Handle(GetConversationQuery request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.Id} not found.");

        return ConversationMapper.ToDto(conversation);
    }
}

public record GetConversationsQuery : IRequest<IReadOnlyList<ConversationSummaryDto>>;

public sealed class GetConversationsQueryHandler : IRequestHandler<GetConversationsQuery, IReadOnlyList<ConversationSummaryDto>>
{
    private readonly IConversationRepository _conversationRepository;

    public GetConversationsQueryHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<IReadOnlyList<ConversationSummaryDto>> Handle(GetConversationsQuery request, CancellationToken cancellationToken)
    {
        var conversations = await _conversationRepository.GetAllAsync(cancellationToken);
        return conversations
            .OrderByDescending(c => c.StartedAt)
            .Select(ConversationMapper.ToSummary)
            .ToList()
            .AsReadOnly();
    }
}
