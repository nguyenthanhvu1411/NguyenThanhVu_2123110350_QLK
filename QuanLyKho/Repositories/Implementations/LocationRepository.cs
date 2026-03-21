using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(WarehouseDbContext context) : base(context) { }

        public async Task<(IEnumerable<Location> Items, int Total)> GetPagedAsync(
            int? warehouseId, string? zone, string? status,
            string? locationType, bool? isActive, string? search,
            int page, int pageSize)
        {
            var query = _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories)
                .Where(l => l.DeletedAt == null);

            if (warehouseId.HasValue)
                query = query.Where(l => l.WarehouseId == warehouseId.Value);

            if (!string.IsNullOrWhiteSpace(zone))
                query = query.Where(l => l.Zone == zone);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(l => l.Status == status);

            if (!string.IsNullOrWhiteSpace(locationType))
                query = query.Where(l => l.LocationType == locationType);

            if (isActive.HasValue)
                query = query.Where(l => l.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(l =>
                    (l.Zone + "-" + l.Rack + "-" + l.Shelf + "-" + l.Bin).ToLower().Contains(s) ||
                    (l.Barcode != null && l.Barcode.ToLower().Contains(s)));
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(l => l.WarehouseId)
                .ThenBy(l => l.Zone)
                .ThenBy(l => l.Rack)
                .ThenBy(l => l.Shelf)
                .ThenBy(l => l.Bin)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Location?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories
                    .Where(i => i.QuantityOnHand > 0))
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(l => l.Id == id && l.DeletedAt == null);
        }

        public async Task<IEnumerable<Location>> GetByWarehouseIdAsync(int warehouseId, bool activeOnly = true)
        {
            var query = _context.Locations
                .Where(l => l.WarehouseId == warehouseId && l.DeletedAt == null);

            if (activeOnly)
                query = query.Where(l => l.IsActive);

            return await query
                .OrderBy(l => l.Zone)
                .ThenBy(l => l.Rack)
                .ThenBy(l => l.Shelf)
                .ThenBy(l => l.Bin)
                .ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetAvailableLocationsAsync(int warehouseId, int limit = 10)
        {
            return await _context.Locations
                .Where(l =>
                    l.WarehouseId == warehouseId &&
                    l.Status == "Empty" &&
                    l.IsActive &&
                    l.DeletedAt == null)
                .OrderBy(l => l.Zone)
                .ThenBy(l => l.Rack)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<bool> LocationExistsAsync(
            int warehouseId, string zone, string rack, string shelf, string bin,
            int? excludeId = null)
        {
            return await _context.Locations
                .AnyAsync(l =>
                    l.WarehouseId == warehouseId &&
                    l.Zone == zone && l.Rack == rack &&
                    l.Shelf == shelf && l.Bin == bin &&
                    l.DeletedAt == null &&
                    (excludeId == null || l.Id != excludeId));
        }

        public async Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null)
        {
            return await _context.Locations
                .AnyAsync(l =>
                    l.Barcode == barcode &&
                    l.DeletedAt == null &&
                    (excludeId == null || l.Id != excludeId));
        }

        public async Task<bool> HasActiveInventoryAsync(int id)
        {
            return await _context.Inventories
                .AnyAsync(i => i.LocationId == id && i.QuantityOnHand > 0);
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            await _context.Locations
                .Where(l => l.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.Status, status));
        }

        public async Task<int> BulkCreateAsync(IEnumerable<Location> locations)
        {
            var list = locations.ToList();
            await _context.Locations.AddRangeAsync(list);
            await _context.SaveChangesAsync();
            return list.Count;
        }
    }
}