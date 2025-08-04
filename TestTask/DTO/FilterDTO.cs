using TestTask.Entities;

namespace TestTask.DTO;

public class FilterDto
{
    public bool? IsActive { get; set; }
    public string SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<string> DocumentNumbers { get; set; }
    public List<Guid> ResourceIds { get; set; }
    public List<Guid> UnitOfMeasureIds { get; set; }
    public List<ShipmentStatus> Statuses { get; set; }
    public decimal? MinQuantity { get; set; }
    public decimal? MaxQuantity { get; set; }
    public int? PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 20;
}