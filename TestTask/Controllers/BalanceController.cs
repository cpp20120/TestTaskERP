using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;
using Microsoft.AspNetCore.Authorization;

namespace TestTask.Controllers;

[ApiController]
[Route("api/balances")]
[ApiExplorerSettings(IgnoreApi = false)] // Явно указываем, что этот контроллер должен быть виден в Swagger
public class BalancesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;
    private readonly ILogger<BalancesController> _logger;

    public BalancesController(IWarehouseService warehouseService, ILogger<BalancesController> logger)
    {
        _warehouseService = warehouseService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Balance>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
    {
        try
        {
            var balances = await _warehouseService.GetBalances(filter);
            return Ok(balances);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting balances");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{resourceId}/{unitOfMeasureId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Balance))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get(Guid resourceId, Guid unitOfMeasureId)
    {
        try
        {
            var balance = await _warehouseService.GetBalance(resourceId, unitOfMeasureId);
            if (balance == null) return NotFound();
            return Ok(balance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting balance for resource {resourceId} and unit {unitOfMeasureId}");
            return StatusCode(500, "Internal server error");
        }
    }
}