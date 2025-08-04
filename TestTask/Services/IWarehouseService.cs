using TestTask.DTO;
using TestTask.Entities;

namespace TestTask.Services;

public interface IWarehouseService
{
    Task<Resource> CreateResource(Resource resource);
    Task ArchiveResource(Guid id);
    Task<IEnumerable<Resource>> GetResources(FilterDto filter);
    Task<Resource?> GetResource(Guid id);
    
    Task<UnitOfMeasure> CreateUnitOfMeasure(UnitOfMeasure unit);
    Task ArchiveUnitOfMeasure(Guid id);
    Task<IEnumerable<UnitOfMeasure>> GetUnitOfMeasures(FilterDto filter);
    
    Task<Client> CreateClient(Client client);
    Task ArchiveClient(Guid id);
    Task<IEnumerable<Client>> GetClients(FilterDto filter);
    
    Task<IEnumerable<Balance>> GetBalances(FilterDto filter);
    Task<Balance?> GetBalance(Guid resourceId, Guid unitOfMeasureId);

    
    Task<ReceiptDocument> CreateReceiptDocument(ReceiptDocument document);
    Task UpdateReceiptDocument(ReceiptDocument document);
    Task DeleteReceiptDocument(Guid id);
    Task<ReceiptDocument> GetReceiptDocument(Guid id);
    Task<IEnumerable<ReceiptDocument>> GetReceiptDocuments(FilterDto filter);
    
    Task<ShipmentDocument> CreateShipmentDocument(ShipmentDocument document);
    Task UpdateShipmentDocument(ShipmentDocument document);
    Task DeleteShipmentDocument(Guid id);
    Task SignShipmentDocument(Guid id);
    Task CancelShipmentDocument(Guid id);
    Task<ShipmentDocument> GetShipmentDocument(Guid id);
    Task<IEnumerable<ShipmentDocument>> GetShipmentDocuments(FilterDto filter);
}