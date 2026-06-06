using EngineeringEnglishCoach.Application.Features.WrongWords.Commands;
using EngineeringEnglishCoach.Application.Features.WrongWords.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class WrongWordsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WrongWordsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WrongWordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWrongWords(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWrongWordsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{wordId:int}/resolve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResolveWrongWord(int wordId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ResolveWrongWordCommand(wordId), cancellationToken);
        return NoContent();
    }
}
