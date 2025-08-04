using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/shipments")]
    public class ShipmentsController(IWarehouseService warehouseService, ILogger<ShipmentsController> logger)
        : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            try
            {
                var shipments = await warehouseService.GetShipmentDocuments(filter);
                return Ok(shipments);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting shipment documents");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var shipment = await warehouseService.GetShipmentDocument(id);
                if (shipment == null) return NotFound();
                return Ok(shipment);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error getting shipment document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShipmentDocument document)
        {
            try
            {
                var createdDocument = await warehouseService.CreateShipmentDocument(document);
                return CreatedAtAction(nameof(GetById), new { id = createdDocument.Id }, createdDocument);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating shipment document");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ShipmentDocument document)
        {
            try
            {
                if (id != document.Id) return BadRequest("ID mismatch");
                await warehouseService.UpdateShipmentDocument(document);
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
                logger.LogError(ex, $"Error updating shipment document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await warehouseService.DeleteShipmentDocument(id);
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
                logger.LogError(ex, $"Error deleting shipment document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/sign")]
        public async Task<IActionResult> Sign(Guid id)
        {
            try
            {
                await warehouseService.SignShipmentDocument(id);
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
                logger.LogError(ex, $"Error signing shipment document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                await warehouseService.CancelShipmentDocument(id);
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
                logger.LogError(ex, $"Error cancelling shipment document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}