using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Application.Commands.CreateExpense;
using ExpenseTracker.Application.Commands.ImportExpensesFromCsv;
using ExpenseTracker.Application.Queries.GetStatistics;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpensesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Created("", result);
    }

    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportCsv(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is empty or not provided.");

        if (!file.FileName.EndsWith(".csv", System.StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only CSV files are allowed.");

        using var stream = file.OpenReadStream();
        var command = new ImportExpensesFromCsvCommand(stream);
        var importedCount = await _mediator.Send(command, cancellationToken);

        return Ok(new { Message = $"Successfully imported {importedCount} expenses." });
    }

    [HttpGet("statistics")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
    {
        var query = new GetStatisticsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
