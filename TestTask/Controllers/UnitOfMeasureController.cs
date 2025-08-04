using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/unitsofmeasure")]
    public class UnitOfMeasuresController(IWarehouseService warehouseService, ILogger<UnitOfMeasuresController> logger)
        : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            try
            {
                var units = await warehouseService.GetUnitOfMeasures(filter);
                return Ok(units);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting units of measure");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UnitOfMeasure unit)
        {
            try
            {
                var createdUnit = await warehouseService.CreateUnitOfMeasure(unit);
                return CreatedAtAction(nameof(GetAll), new { id = createdUnit.Id }, createdUnit);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating unit of measure");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/archive")]
        public async Task<IActionResult> Archive(Guid id)
        {
            try
            {
                await warehouseService.ArchiveUnitOfMeasure(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error archiving unit of measure with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}