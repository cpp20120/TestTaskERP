namespace TestTask.Entities;

public class ReceiptDocument
{
    public Guid Id { get; set; }
    public string Number { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public ICollection<ReceiptResource> Resources { get; set; }
}