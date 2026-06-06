using EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;
using EngineeringEnglishCoach.Application.Features.Vocabulary.DTOs;
using EngineeringEnglishCoach.Application.Features.Vocabulary.Queries;
using EngineeringEnglishCoach.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class WordsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WordsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWords(
        [FromQuery] string? search,
        [FromQuery] WordCategory? category,
        [FromQuery] WordDifficulty? difficulty,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWordsQuery(search, category, difficulty), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWord(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWordByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWord([FromBody] CreateWordRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateWordCommand(
            request.Term, request.Meaning, request.Category,
            request.Difficulty, request.Source, request.Notes,
            request.ChineseMeaning, request.Tags);

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetWord), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateWord(int id, [FromBody] UpdateWordRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateWordCommand(
            id, request.Term, request.Meaning, request.Category,
            request.Difficulty, request.Source, request.Notes,
            request.ChineseMeaning, request.Tags);

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteWord(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteWordCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("import")]
    [ProducesResponseType(typeof(ImportResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportFromCsv(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("No file provided.");

        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only CSV files are accepted.");

        var rows = new List<ImportWordRow>();
        using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);

        var header = await reader.ReadLineAsync(cancellationToken);
        if (header is null)
            return BadRequest("File is empty.");

        string? line;
        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            var parts = line.Split(',');
            if (parts.Length >= 4)
            {
                rows.Add(new ImportWordRow(
                    Term: parts[0].Trim(),
                    Meaning: parts[1].Trim(),
                    Category: parts[2].Trim(),
                    Difficulty: parts[3].Trim(),
                    Source: parts.Length > 4 ? parts[4].Trim() : null,
                    Notes: parts.Length > 5 ? parts[5].Trim() : null,
                    Tags: parts.Length > 6 ? parts[6].Trim() : null,
                    ChineseMeaning: parts.Length > 7 ? parts[7].Trim() : null));
            }
        }

        var result = await _mediator.Send(new ImportWordsFromCsvCommand(rows), cancellationToken);
        return Ok(result);
    }
}
