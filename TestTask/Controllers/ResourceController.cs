using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/resources")]
    public class ResourcesController(IWarehouseService warehouseService, ILogger<ResourcesController> logger)
        : ControllerBase
    {
        [HttpGet]   
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            try
            {
                var resources = await warehouseService.GetResources(filter);
                return Ok(resources);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting resources");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var resource = await warehouseService.GetResource(id);
                if (resource == null) return NotFound();
                return Ok(resource);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error getting resource with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Resource resource)
        {
            try
            {
                var createdResource = await warehouseService.CreateResource(resource);
                return CreatedAtAction(nameof(GetById), new { id = createdResource.Id }, createdResource);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating resource");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/archive")]
        public async Task<IActionResult> Archive(Guid id)
        {
            try
            {
                await warehouseService.ArchiveResource(id);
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
                logger.LogError(ex, $"Error archiving resource with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}