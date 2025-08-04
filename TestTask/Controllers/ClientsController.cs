using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientsController(IWarehouseService warehouseService, ILogger<ClientsController> logger)
        : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            try
            {
                var clients = await warehouseService.GetClients(filter);
                return Ok(clients);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting clients");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            try
            {
                var createdClient = await warehouseService.CreateClient(client);
                return CreatedAtAction(nameof(GetAll), new { id = createdClient.Id }, createdClient);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating client");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/archive")]
        public async Task<IActionResult> Archive(Guid id)
        {
            try
            {
                await warehouseService.ArchiveClient(id);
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
                logger.LogError(ex, $"Error archiving client with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}