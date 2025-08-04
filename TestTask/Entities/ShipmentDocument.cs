namespace TestTask.Entities;

public class ShipmentDocument
{
    public Guid Id { get; set; }
    public string Number { get; set; }
    public Guid ClientId { get; set; }
    public Client Client { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Draft;
    public ICollection<ShipmentResource> Resources { get; set; }
}