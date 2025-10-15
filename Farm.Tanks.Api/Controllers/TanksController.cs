using Farm.Tanks.Application.Abstractions;
using Farm.Tanks.Application.DTOs.Tanks;
using Farm.Tanks.Api.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Farm.Tanks.Api.Controllers;

[ApiController]
[Route("api/tanks")]
public sealed class TanksController : ControllerBase
{
    private readonly ITankQueries _queries;
    private readonly ITankCommands _commands;
    private readonly IHubContext<TanksHub> _hubContext;

    public TanksController(ITankQueries queries, ITankCommands commands, IHubContext<TanksHub> hubContext)
    {
        _queries = queries;
        _commands = commands;
        _hubContext = hubContext;
    }

    // tank list (all data)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TankListItemQueryDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _queries.ListAsync(cancellationToken));

    // tank list (only critical state)
    [HttpGet("critical")]
    public async Task<ActionResult<IReadOnlyList<TankListItemQueryDto>>> GetCritical(CancellationToken cancellationToken)
        => Ok(await _queries.ListCriticalAsync(cancellationToken));

    // tank detail - current fill level
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TankDetailQueryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var dto = await _queries.GetDetailAsync(id, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    // update tank list (with new data)
    [HttpPost("readings")]
    public async Task<IActionResult> UpsertReading([FromBody] TankReadingCommandDto dto, CancellationToken cancellationToken)
    {
        await _commands.UpsertReadingAsync(dto, cancellationToken);
        await _hubContext.Clients.All.SendAsync("readingUpdated", dto, cancellationToken);
        return Accepted();
    }
}
