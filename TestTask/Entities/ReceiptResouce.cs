namespace TestTask.Entities;

public class ReceiptResource
{
    public Guid Id { get; set; }
    public Guid ReceiptDocumentId { get; set; }
    public ReceiptDocument ReceiptDocument { get; set; }
    public Guid ResourceId { get; set; }
    public Resource Resource { get; set; }
    public Guid UnitOfMeasureId { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; }
    public decimal Quantity { get; set; }
}