using TestTask.DTO;
using TestTask.Entities;

namespace TestTask.Extensions
{
    public static class QueryExtensions
    {
        public static IQueryable<ReceiptDocument> ApplyFilter(this IQueryable<ReceiptDocument> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.StartDate.HasValue)
                query = query.Where(d => d.Date >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(d => d.Date <= filter.EndDate.Value);

            if (filter.DocumentNumbers != null && filter.DocumentNumbers.Any())
                query = query.Where(d => filter.DocumentNumbers.Contains(d.Number));

            if (filter.ResourceIds != null && filter.ResourceIds.Any())
                query = query.Where(d => d.Resources.Any(r => filter.ResourceIds.Contains(r.ResourceId)));

            if (filter.UnitOfMeasureIds != null && filter.UnitOfMeasureIds.Any())
                query = query.Where(d => d.Resources.Any(r => filter.UnitOfMeasureIds.Contains(r.UnitOfMeasureId)));

            return query;
        }

        public static IQueryable<ShipmentDocument> ApplyFilter(this IQueryable<ShipmentDocument> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.StartDate.HasValue)
                query = query.Where(d => d.Date >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(d => d.Date <= filter.EndDate.Value);

            if (filter.DocumentNumbers != null && filter.DocumentNumbers.Any())
                query = query.Where(d => filter.DocumentNumbers.Contains(d.Number));

            if (filter.ResourceIds != null && filter.ResourceIds.Any())
                query = query.Where(d => d.Resources.Any(r => filter.ResourceIds.Contains(r.ResourceId)));

            if (filter.UnitOfMeasureIds != null && filter.UnitOfMeasureIds.Any())
                query = query.Where(d => d.Resources.Any(r => filter.UnitOfMeasureIds.Contains(r.UnitOfMeasureId)));

            if (filter.Statuses != null && filter.Statuses.Any())
                query = query.Where(d => filter.Statuses.Contains(d.Status));

            return query;
        }

        public static IQueryable<Balance> ApplyFilter(this IQueryable<Balance> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.ResourceIds != null && filter.ResourceIds.Any())
                query = query.Where(b => filter.ResourceIds.Contains(b.ResourceId));

            if (filter.UnitOfMeasureIds != null && filter.UnitOfMeasureIds.Any())
                query = query.Where(b => filter.UnitOfMeasureIds.Contains(b.UnitOfMeasureId));

            if (filter.MinQuantity.HasValue)
                query = query.Where(b => b.Quantity >= filter.MinQuantity.Value);

            if (filter.MaxQuantity.HasValue)
                query = query.Where(b => b.Quantity <= filter.MaxQuantity.Value);

            return query;
        }

        public static IQueryable<Resource> ApplyFilter(this IQueryable<Resource> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.IsActive.HasValue)
                query = query.Where(r => r.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
                query = query.Where(r => r.Name.Contains(filter.SearchTerm));

            return query;
        }

        public static IQueryable<UnitOfMeasure> ApplyFilter(this IQueryable<UnitOfMeasure> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.IsActive.HasValue)
                query = query.Where(u => u.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
                query = query.Where(u => u.Name.Contains(filter.SearchTerm));

            return query;
        }

        public static IQueryable<Client> ApplyFilter(this IQueryable<Client> query, FilterDto filter)
        {
            if (filter == null) return query;

            if (filter.IsActive.HasValue)
                query = query.Where(c => c.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
                query = query.Where(c => 
                    c.Name.Contains(filter.SearchTerm) || 
                    c.Address.Contains(filter.SearchTerm));

            return query;
        }

        public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, FilterDto filter)
        {
            if (filter?.PageNumber.HasValue == true && filter?.PageSize.HasValue == true)
            {
                return query
                    .Skip((filter.PageNumber.Value - 1) * filter.PageSize.Value)
                    .Take(filter.PageSize.Value);
            }

            return query;
        }
    }
}