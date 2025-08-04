using Microsoft.EntityFrameworkCore;
using TestTask.Data;
using TestTask.DTO;
using TestTask.Entities;
using TestTask.Extensions;

namespace TestTask.Services;

public class WarehouseService : IWarehouseService
{
    private readonly WarehouseDbContext _context;
    private readonly ILogger<WarehouseService> _logger;

    public WarehouseService(WarehouseDbContext context, ILogger<WarehouseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Resource> CreateResource(Resource resource)
    {
        if (await _context.Resources.AnyAsync(r => r.Name == resource.Name))
            throw new InvalidOperationException("Resource with this name already exists");
            
        _context.Resources.Add(resource);
        await _context.SaveChangesAsync();
        return resource;
    }

    public async Task ArchiveResource(Guid id)
    {
        var resource = await _context.Resources.FindAsync(id);
        if (resource == null)
            throw new KeyNotFoundException("Resource not found");
            
        var isUsed = await _context.ReceiptResources.AnyAsync(rr => rr.ResourceId == id && rr.ReceiptDocument.Date >= DateTime.UtcNow.AddYears(-1)) ||
                     await _context.ShipmentResources.AnyAsync(sr => sr.ResourceId == id && sr.ShipmentDocument.Status != ShipmentStatus.Cancelled);
        
        if (isUsed)
            throw new InvalidOperationException("Cannot archive resource that is being used in active documents");
            
        resource.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Resource>> GetResources(FilterDto filter)
    {
        var query = _context.Resources.AsQueryable();
        
        if (filter.IsActive.HasValue)
            query = query.Where(r => r.IsActive == filter.IsActive);
            
        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(r => r.Name.Contains(filter.SearchTerm));
            
        return await query.ToListAsync();
    }
    
    public async Task<Resource?> GetResource(Guid id)
    {
        return await _context.Resources
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<UnitOfMeasure> CreateUnitOfMeasure(UnitOfMeasure unit)
    {
        if (await _context.UnitOfMeasures.AnyAsync(u => u.Name == unit.Name))
            throw new InvalidOperationException("Unit of measure with this name already exists");
            
        _context.UnitOfMeasures.Add(unit);
        await _context.SaveChangesAsync();
        return unit;
    }

    public async Task ArchiveUnitOfMeasure(Guid id)
    {
        var unit = await _context.UnitOfMeasures.FindAsync(id);
        if (unit == null)
            throw new KeyNotFoundException("Unit of measure not found");
            
        var isUsed = await _context.ReceiptResources.AnyAsync(rr => rr.UnitOfMeasureId == id && rr.ReceiptDocument.Date >= DateTime.UtcNow.AddYears(-1)) ||
                     await _context.ShipmentResources.AnyAsync(sr => sr.UnitOfMeasureId == id && sr.ShipmentDocument.Status != ShipmentStatus.Cancelled) ||
                     await _context.Balances.AnyAsync(b => b.UnitOfMeasureId == id);
        
        if (isUsed)
            throw new InvalidOperationException("Cannot archive unit of measure that is being used");
            
        unit.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<UnitOfMeasure>> GetUnitOfMeasures(FilterDto filter)
    {
        var query = _context.UnitOfMeasures.AsQueryable();
        
        if (filter.IsActive.HasValue)
            query = query.Where(u => u.IsActive == filter.IsActive);
            
        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(u => u.Name.Contains(filter.SearchTerm));
            
        return await query.ToListAsync();
    }

    public async Task<Client> CreateClient(Client client)
    {
        if (await _context.Clients.AnyAsync(c => c.Name == client.Name))
            throw new InvalidOperationException("Client with this name already exists");
            
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task ArchiveClient(Guid id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            throw new KeyNotFoundException("Client not found");
            
        var hasActiveShipments = await _context.ShipmentDocuments.AnyAsync(sd => sd.ClientId == id && sd.Status != ShipmentStatus.Cancelled);
        
        if (hasActiveShipments)
            throw new InvalidOperationException("Cannot archive client with active shipments");
            
        client.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Client>> GetClients(FilterDto filter)
    {
        var query = _context.Clients.AsQueryable();
        
        if (filter.IsActive.HasValue)
            query = query.Where(c => c.IsActive == filter.IsActive);
            
        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(c => c.Name.Contains(filter.SearchTerm) || c.Address.Contains(filter.SearchTerm));
            
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Balance>> GetBalances(FilterDto filter)
    {
        var query = _context.Balances
            .Include(b => b.Resource)
            .Include(b => b.UnitOfMeasure)
            .AsQueryable();
            
        if (filter.ResourceIds != null && filter.ResourceIds.Any())
            query = query.Where(b => filter.ResourceIds.Contains(b.ResourceId));
            
        if (filter.UnitOfMeasureIds != null && filter.UnitOfMeasureIds.Any())
            query = query.Where(b => filter.UnitOfMeasureIds.Contains(b.UnitOfMeasureId));
            
        if (filter.MinQuantity.HasValue)
            query = query.Where(b => b.Quantity >= filter.MinQuantity);
            
        if (filter.MaxQuantity.HasValue)
            query = query.Where(b => b.Quantity <= filter.MaxQuantity);
            
        return await query.ToListAsync();
    }
    
    public async Task<Balance?> GetBalance(Guid resourceId, Guid unitOfMeasureId)
    {
        return await _context.Balances
            .Include(b => b.Resource)
            .Include(b => b.UnitOfMeasure)
            .FirstOrDefaultAsync(b => 
                b.ResourceId == resourceId && 
                b.UnitOfMeasureId == unitOfMeasureId);
    }

    public async Task<ReceiptDocument> CreateReceiptDocument(ReceiptDocument document)
    {
        if (await _context.ReceiptDocuments.AnyAsync(rd => rd.Number == document.Number))
            throw new InvalidOperationException("Document with this number already exists");
        
        foreach (var resource in document.Resources)
        {
            var res = await _context.Resources.FindAsync(resource.ResourceId);
            if (res == null || !res.IsActive)
                throw new InvalidOperationException($"Resource with ID {resource.ResourceId} is inactive or doesn't exist");
                
            var uom = await _context.UnitOfMeasures.FindAsync(resource.UnitOfMeasureId);
            if (uom == null || !uom.IsActive)
                throw new InvalidOperationException($"Unit of measure with ID {resource.UnitOfMeasureId} is inactive or doesn't exist");
        }
        
        _context.ReceiptDocuments.Add(document);
        await _context.SaveChangesAsync();
        
        foreach (var resource in document.Resources)
        {
            await UpdateBalance(resource.ResourceId, resource.UnitOfMeasureId, resource.Quantity);
        }
        
        return document;
    }

    public async Task UpdateReceiptDocument(ReceiptDocument document)
    {
        var existingDocument = await _context.ReceiptDocuments
            .Include(rd => rd.Resources)
            .FirstOrDefaultAsync(rd => rd.Id == document.Id);
            
        if (existingDocument == null)
            throw new KeyNotFoundException("Document not found");
            
        if (existingDocument.Number != document.Number && 
            await _context.ReceiptDocuments.AnyAsync(rd => rd.Number == document.Number))
        {
            throw new InvalidOperationException("Document with this number already exists");
        }
        
        foreach (var oldResource in existingDocument.Resources)
        {
            await UpdateBalance(oldResource.ResourceId, oldResource.UnitOfMeasureId, -oldResource.Quantity);
        }
        
        foreach (var newResource in document.Resources)
        {
            var res = await _context.Resources.FindAsync(newResource.ResourceId);
            if (res == null || !res.IsActive)
                throw new InvalidOperationException($"Resource with ID {newResource.ResourceId} is inactive or doesn't exist");
                
            var uom = await _context.UnitOfMeasures.FindAsync(newResource.UnitOfMeasureId);
            if (uom == null || !uom.IsActive)
                throw new InvalidOperationException($"Unit of measure with ID {newResource.UnitOfMeasureId} is inactive or doesn't exist");
        }
        
        existingDocument.Number = document.Number;
        existingDocument.Date = document.Date;
        
        _context.ReceiptResources.RemoveRange(existingDocument.Resources);
        existingDocument.Resources = document.Resources;
        
        await _context.SaveChangesAsync();
        
        foreach (var newResource in document.Resources)
        {
            await UpdateBalance(newResource.ResourceId, newResource.UnitOfMeasureId, newResource.Quantity);
        }
    }

    public async Task DeleteReceiptDocument(Guid id)
    {
        var document = await _context.ReceiptDocuments
            .Include(rd => rd.Resources)
            .FirstOrDefaultAsync(rd => rd.Id == id);
            
        if (document == null)
            throw new KeyNotFoundException("Document not found");
            
        foreach (var resource in document.Resources)
        {
            await UpdateBalance(resource.ResourceId, resource.UnitOfMeasureId, -resource.Quantity);
        }
        
        _context.ReceiptDocuments.Remove(document);
        await _context.SaveChangesAsync();
    }

    public async Task<ReceiptDocument> GetReceiptDocument(Guid id)
    {
        return await _context.ReceiptDocuments
            .Include(rd => rd.Resources)
            .ThenInclude(rr => rr.Resource)
            .Include(rd => rd.Resources)
            .ThenInclude(rr => rr.UnitOfMeasure)
            .FirstOrDefaultAsync(rd => rd.Id == id);
    }

    public async Task<IEnumerable<ReceiptDocument>> GetReceiptDocuments(FilterDto filter)
    {
        var query = _context.ReceiptDocuments
            .Include(rd => rd.Resources)
            .ThenInclude(rr => rr.Resource)
            .Include(rd => rd.Resources)
            .ThenInclude(rr => rr.UnitOfMeasure)
            .AsQueryable()
            .ApplyFilter(filter);
            
        return await query.ToListAsync();
    }

    public async Task<ShipmentDocument> CreateShipmentDocument(ShipmentDocument document)
    {
        if (await _context.ShipmentDocuments.AnyAsync(sd => sd.Number == document.Number))
            throw new InvalidOperationException("Document with this number already exists");
            
        if (document.Resources == null || !document.Resources.Any())
            throw new InvalidOperationException("Shipment document must contain at least one resource");
            
        var client = await _context.Clients.FindAsync(document.ClientId);
        if (client == null || !client.IsActive)
            throw new InvalidOperationException("Client is inactive or doesn't exist");
            
        foreach (var resource in document.Resources)
        {
            var res = await _context.Resources.FindAsync(resource.ResourceId);
            if (res == null || !res.IsActive)
                throw new InvalidOperationException($"Resource with ID {resource.ResourceId} is inactive or doesn't exist");
                
            var uom = await _context.UnitOfMeasures.FindAsync(resource.UnitOfMeasureId);
            if (uom == null || !uom.IsActive)
                throw new InvalidOperationException($"Unit of measure with ID {resource.UnitOfMeasureId} is inactive or doesn't exist");
        }
        
        _context.ShipmentDocuments.Add(document);
        await _context.SaveChangesAsync();
        
        return document;
    }

    public async Task UpdateShipmentDocument(ShipmentDocument document)
    {
        var existingDocument = await _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .FirstOrDefaultAsync(sd => sd.Id == document.Id);
            
        if (existingDocument == null)
            throw new KeyNotFoundException("Document not found");
            
        if (existingDocument.Status != ShipmentStatus.Draft)
            throw new InvalidOperationException("Only draft documents can be modified");
            
        if (existingDocument.Number != document.Number && 
            await _context.ShipmentDocuments.AnyAsync(sd => sd.Number == document.Number))
        {
            throw new InvalidOperationException("Document with this number already exists");
        }
        
        if (document.Resources == null || !document.Resources.Any())
            throw new InvalidOperationException("Shipment document must contain at least one resource");
            
        foreach (var newResource in document.Resources)
        {
            var res = await _context.Resources.FindAsync(newResource.ResourceId);
            if (res == null || !res.IsActive)
                throw new InvalidOperationException($"Resource with ID {newResource.ResourceId} is inactive or doesn't exist");
                
            var uom = await _context.UnitOfMeasures.FindAsync(newResource.UnitOfMeasureId);
            if (uom == null || !uom.IsActive)
                throw new InvalidOperationException($"Unit of measure with ID {newResource.UnitOfMeasureId} is inactive or doesn't exist");
        }
        
        existingDocument.Number = document.Number;
        existingDocument.Date = document.Date;
        existingDocument.ClientId = document.ClientId;
        
        _context.ShipmentResources.RemoveRange(existingDocument.Resources);
        existingDocument.Resources = document.Resources;
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteShipmentDocument(Guid id)
    {
        var document = await _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .FirstOrDefaultAsync(sd => sd.Id == id);
            
        if (document == null)
            throw new KeyNotFoundException("Document not found");
            
        if (document.Status != ShipmentStatus.Draft)
            throw new InvalidOperationException("Only draft documents can be deleted");
            
        _context.ShipmentDocuments.Remove(document);
        await _context.SaveChangesAsync();
    }

    public async Task SignShipmentDocument(Guid id)
    {
        var document = await _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .FirstOrDefaultAsync(sd => sd.Id == id);
            
        if (document == null)
            throw new KeyNotFoundException("Document not found");
            
        if (document.Status != ShipmentStatus.Draft)
            throw new InvalidOperationException("Only draft documents can be signed");
            
        foreach (var resource in document.Resources)
        {
            var balance = await _context.Balances
                .FirstOrDefaultAsync(b => b.ResourceId == resource.ResourceId && 
                                       b.UnitOfMeasureId == resource.UnitOfMeasureId);
                                       
            if (balance == null || balance.Quantity < resource.Quantity)
                throw new InvalidOperationException($"Not enough {resource.Resource.Name} in stock");
        }
        
        foreach (var resource in document.Resources)
        {
            var balance = await _context.Balances
                .FirstOrDefaultAsync(b => b.ResourceId == resource.ResourceId && 
                                       b.UnitOfMeasureId == resource.UnitOfMeasureId);
                                       
            balance.Quantity -= resource.Quantity;
        }
        
        document.Status = ShipmentStatus.Signed;
        await _context.SaveChangesAsync();
    }

    public async Task CancelShipmentDocument(Guid id)
    {
        var document = await _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .FirstOrDefaultAsync(sd => sd.Id == id);
            
        if (document == null)
            throw new KeyNotFoundException("Document not found");
            
        if (document.Status != ShipmentStatus.Signed)
            throw new InvalidOperationException("Only signed documents can be cancelled");
            
        foreach (var resource in document.Resources)
        {
            var balance = await _context.Balances
                .FirstOrDefaultAsync(b => b.ResourceId == resource.ResourceId && 
                                       b.UnitOfMeasureId == resource.UnitOfMeasureId);
                                       
            balance.Quantity += resource.Quantity;
        }
        
        document.Status = ShipmentStatus.Cancelled;
        await _context.SaveChangesAsync();
    }

    public async Task<ShipmentDocument> GetShipmentDocument(Guid id)
    {
        return await _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .ThenInclude(sr => sr.Resource)
            .Include(sd => sd.Resources)
            .ThenInclude(sr => sr.UnitOfMeasure)
            .Include(sd => sd.Client)
            .FirstOrDefaultAsync(sd => sd.Id == id);
    }

    public async Task<IEnumerable<ShipmentDocument>> GetShipmentDocuments(FilterDto filter)
    {
        var query = _context.ShipmentDocuments
            .Include(sd => sd.Resources)
            .ThenInclude(sr => sr.Resource)
            .Include(sd => sd.Resources)
            .ThenInclude(sr => sr.UnitOfMeasure)
            .Include(sd => sd.Client)
            .AsQueryable()
            .ApplyFilter(filter);
            
        if (filter.Statuses != null && filter.Statuses.Any())
            query = query.Where(sd => filter.Statuses.Contains(sd.Status));
            
        return await query.ToListAsync();
    }

    private async Task UpdateBalance(Guid resourceId, Guid unitOfMeasureId, decimal quantity)
    {
        var balance = await _context.Balances
            .FirstOrDefaultAsync(b => b.ResourceId == resourceId && b.UnitOfMeasureId == unitOfMeasureId);
            
        if (balance == null)
        {
            balance = new Balance
            {
                ResourceId = resourceId,
                UnitOfMeasureId = unitOfMeasureId,
                Quantity = quantity
            };
            _context.Balances.Add(balance);
        }
        else
        {
            balance.Quantity += quantity;
            
            if (balance.Quantity < 0)
                throw new InvalidOperationException("Insufficient stock");
        }
        
        await _context.SaveChangesAsync();
    }
}