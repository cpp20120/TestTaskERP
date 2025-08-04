using Microsoft.AspNetCore.Mvc;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Services;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/receipts")]
    public class ReceiptsController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;
        private readonly ILogger<ReceiptsController> _logger;

        public ReceiptsController(IWarehouseService warehouseService, ILogger<ReceiptsController> logger)
        {
            _warehouseService = warehouseService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterDto filter)
        {
            try
            {
                var receipts = await _warehouseService.GetReceiptDocuments(filter);
                return Ok(receipts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting receipt documents");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var receipt = await _warehouseService.GetReceiptDocument(id);
                if (receipt == null) return NotFound();
                return Ok(receipt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting receipt document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReceiptDocument document)
        {
            try
            {
                var createdDocument = await _warehouseService.CreateReceiptDocument(document);
                return CreatedAtAction(nameof(GetById), new { id = createdDocument.Id }, createdDocument);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating receipt document");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ReceiptDocument document)
        {
            try
            {
                if (id != document.Id) return BadRequest("ID mismatch");
                await _warehouseService.UpdateReceiptDocument(document);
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
                _logger.LogError(ex, $"Error updating receipt document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _warehouseService.DeleteReceiptDocument(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting receipt document with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}