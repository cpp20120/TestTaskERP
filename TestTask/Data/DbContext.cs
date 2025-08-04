using Microsoft.EntityFrameworkCore;
using TestTask.Entities;

namespace TestTask.Data;

public class WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : DbContext(options)
{
    public DbSet<Resource> Resources { get; set; }
    public DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Balance> Balances { get; set; }
    public DbSet<ReceiptDocument> ReceiptDocuments { get; set; }
    public DbSet<ReceiptResource> ReceiptResources { get; set; }
    public DbSet<ShipmentDocument> ShipmentDocuments { get; set; }
    public DbSet<ShipmentResource> ShipmentResources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Resource>()
            .HasIndex(r => r.Name)
            .IsUnique();
            
        modelBuilder.Entity<UnitOfMeasure>()
            .HasIndex(u => u.Name)
            .IsUnique();
            
        modelBuilder.Entity<Client>()
            .HasIndex(c => c.Name)
            .IsUnique();
            
        modelBuilder.Entity<ReceiptDocument>()
            .HasIndex(r => r.Number)
            .IsUnique();
            
        modelBuilder.Entity<ShipmentDocument>()
            .HasIndex(s => s.Number)
            .IsUnique();
            
        modelBuilder.Entity<Balance>()
            .HasIndex(b => new { b.ResourceId, b.UnitOfMeasureId })
            .IsUnique();
    }
}