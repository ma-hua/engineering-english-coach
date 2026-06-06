using EngineeringEnglishCoach.Application.Features.Phrases.DTOs;
using EngineeringEnglishCoach.Application.Features.Phrases.Queries;
using EngineeringEnglishCoach.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PhrasesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PhrasesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PhraseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPhrases(
        [FromQuery] string? search,
        [FromQuery] WordCategory? category,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPhrasesQuery(search, category), cancellationToken);
        return Ok(result);
    }
}
