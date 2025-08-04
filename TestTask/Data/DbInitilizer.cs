using Microsoft.EntityFrameworkCore;
using TestTask.Entities;

namespace TestTask.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(WarehouseDbContext context)
        {
            if (!await context.Database.CanConnectAsync() || 
                !await context.UnitOfMeasures.AnyAsync())
            {
                var units = new List<UnitOfMeasure>
                {
                    new() { Name = "Piece", IsActive = true },
                    new() { Name = "Kilogram", IsActive = true },
                    new() { Name = "Liter", IsActive = true }
                };
                
                await context.UnitOfMeasures.AddRangeAsync(units);
                await context.SaveChangesAsync();
            }
        }
    }
}