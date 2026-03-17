using MES.Simulator.Application.Mapping;
using MES.Simulator.Application.ViewModels;
using MES.Simulator.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.Simulator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    public TelemetryController(ITelemetryRepository repository) => _repository = repository;

    [HttpGet("{machineId}/recent")]
    public async Task<ActionResult<IReadOnlyList<TelemetryViewModel>>> GetRecent(
        string machineId,
        [FromQuery] int count = 50,
        CancellationToken cancellationToken = default)
    {
        var readings = await _repository.GetRecentAsync(machineId, count, cancellationToken);
        var viewModels = readings.Select(r => r.ToDto().ToViewModel()).ToList();
        return Ok(viewModels);
    }
}
