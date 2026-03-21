using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.DTOs.Location;
using QuanLyKho.Entities;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class LocationService : ILocationService
    {
        private readonly WarehouseDbContext _context;

        public LocationService(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LocationListDTo>> GetAllAsync(LocationQueryDTo query)
        {
            var q = _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories)
                .Where(l => l.DeletedAt == null);

            if (query.WarehouseId.HasValue)
                q = q.Where(l => l.WarehouseId == query.WarehouseId.Value);

            if (!string.IsNullOrWhiteSpace(query.Zone))
                q = q.Where(l => l.Zone == query.Zone.Trim().ToUpper());

            if (!string.IsNullOrWhiteSpace(query.Status))
                q = q.Where(l => l.Status == query.Status);

            if (!string.IsNullOrWhiteSpace(query.LocationType))
                q = q.Where(l => l.LocationType == query.LocationType);

            if (query.IsActive.HasValue)
                q = q.Where(l => l.IsActive == query.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim().ToLower();
                q = q.Where(l =>
                    (l.Zone + "-" + l.Rack + "-" + l.Shelf + "-" + l.Bin)
                        .ToLower().Contains(s) ||
                    (l.Barcode != null && l.Barcode.ToLower().Contains(s)));
            }

            var locations = await q
                .OrderBy(l => l.WarehouseId)
                .ThenBy(l => l.Zone)
                .ThenBy(l => l.Rack)
                .ThenBy(l => l.Shelf)
                .ThenBy(l => l.Bin)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return locations.Select(MapToListDto);
        }

        public async Task<LocationDTo> GetByIdAsync(int id)
        {
            var location = await _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories.Where(i => i.QuantityOnHand > 0))
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(l => l.Id == id && l.DeletedAt == null);

            if (location == null)
                throw new KeyNotFoundException($"Không tìm thấy vị trí Id={id}");

            return MapToDto(location);
        }

        public async Task<IEnumerable<LocationListDTo>> GetByWarehouseAsync(int warehouseId)
        {
            var locations = await _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories)
                .Where(l => l.WarehouseId == warehouseId && l.IsActive && l.DeletedAt == null)
                .OrderBy(l => l.Zone).ThenBy(l => l.Rack)
                .ThenBy(l => l.Shelf).ThenBy(l => l.Bin)
                .ToListAsync();

            return locations.Select(MapToListDto);
        }

        public async Task<IEnumerable<LocationListDTo>> GetAvailableAsync(int warehouseId, int limit = 10)
        {
            var locations = await _context.Locations
                .Include(l => l.Warehouse)
                .Include(l => l.Inventories)
                .Where(l =>
                    l.WarehouseId == warehouseId &&
                    l.Status == "Empty" &&
                    l.IsActive &&
                    l.DeletedAt == null)
                .OrderBy(l => l.Zone).ThenBy(l => l.Rack)
                .Take(limit)
                .ToListAsync();

            return locations.Select(MapToListDto);
        }

        public async Task<LocationDTo> CreateAsync(CreateLocationDTo dto, string createdBy)
        {
            var warehouseExists = await _context.Warehouses
                .AnyAsync(w => w.Id == dto.WarehouseId && !w.IsDeleted);
            if (!warehouseExists)
                throw new InvalidOperationException($"Kho Id={dto.WarehouseId} không tồn tại");

            var zone = dto.Zone.Trim().ToUpper();
            var rack = dto.Rack.Trim().ToUpper();
            var shelf = dto.Shelf.Trim().ToUpper();
            var bin = dto.Bin.Trim().ToUpper();

            var locationExists = await _context.Locations.AnyAsync(l =>
                l.WarehouseId == dto.WarehouseId &&
                l.Zone == zone && l.Rack == rack &&
                l.Shelf == shelf && l.Bin == bin &&
                l.DeletedAt == null);

            if (locationExists)
                throw new InvalidOperationException(
                    $"Vị trí {zone}-{rack}-{shelf}-{bin} đã tồn tại trong kho này");

            if (!string.IsNullOrEmpty(dto.Barcode))
            {
                var barcodeExists = await _context.Locations
                    .AnyAsync(l => l.Barcode == dto.Barcode && l.DeletedAt == null);
                if (barcodeExists)
                    throw new InvalidOperationException($"Barcode '{dto.Barcode}' đã được sử dụng");
            }

            var location = new Location
            {
                WarehouseId = dto.WarehouseId,
                Zone = zone,
                Rack = rack,
                Shelf = shelf,
                Bin = bin,
                Barcode = dto.Barcode?.Trim(),
                LocationType = dto.LocationType,
                CapacityVolume = dto.CapacityVolume,
                CapacityWeight = dto.CapacityWeight,
                Status = "Empty",
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(location.Id);
        }

        public async Task UpdateAsync(int id, UpdateLocationDTo dto, string updatedBy)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == id && l.DeletedAt == null);

            if (location == null)
                throw new KeyNotFoundException($"Không tìm thấy vị trí Id={id}");

            if (!string.IsNullOrEmpty(dto.Barcode) && dto.Barcode != location.Barcode)
            {
                var barcodeExists = await _context.Locations.AnyAsync(l =>
                    l.Barcode == dto.Barcode && l.DeletedAt == null && l.Id != id);
                if (barcodeExists)
                    throw new InvalidOperationException($"Barcode '{dto.Barcode}' đã được sử dụng");
            }

            if (!dto.IsActive)
            {
                var hasInventory = await _context.Inventories
                    .AnyAsync(i => i.LocationId == id && i.QuantityOnHand > 0);
                if (hasInventory)
                    throw new InvalidOperationException(
                        "Không thể vô hiệu hóa vị trí đang lưu trữ hàng hóa");
            }

            location.Barcode = dto.Barcode?.Trim();
            location.LocationType = dto.LocationType;
            location.CapacityVolume = dto.CapacityVolume;
            location.CapacityWeight = dto.CapacityWeight;
            location.Status = dto.Status;
            location.IsActive = dto.IsActive;
            location.UpdatedBy = updatedBy;
            location.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string deletedBy)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == id && l.DeletedAt == null);

            if (location == null)
                throw new KeyNotFoundException($"Không tìm thấy vị trí Id={id}");

            var hasInventory = await _context.Inventories
                .AnyAsync(i => i.LocationId == id && i.QuantityOnHand > 0);
            if (hasInventory)
                throw new InvalidOperationException("Không thể xóa vị trí đang lưu trữ hàng hóa");

            location.DeletedAt = DateTime.UtcNow;
      

            await _context.SaveChangesAsync();
        }

        public async Task<int> BulkCreateAsync(BulkCreateLocationDTo dto, string createdBy)
        {
            var warehouseExists = await _context.Warehouses
                .AnyAsync(w => w.Id == dto.WarehouseId && !w.IsDeleted);
            if (!warehouseExists)
                throw new InvalidOperationException($"Kho Id={dto.WarehouseId} không tồn tại");

            var zone = dto.Zone.Trim().ToUpper();
            var toCreate = new List<Location>();
            int skipped = 0;

            for (int r = dto.RackFrom; r <= dto.RackTo; r++)
                for (int s = dto.ShelfFrom; s <= dto.ShelfTo; s++)
                    for (int b = dto.BinFrom; b <= dto.BinTo; b++)
                    {
                        var rack = r.ToString("D2");
                        var shelf = s.ToString("D2");
                        var bin = b.ToString("D2");

                        var exists = await _context.Locations.AnyAsync(l =>
                            l.WarehouseId == dto.WarehouseId &&
                            l.Zone == zone && l.Rack == rack &&
                            l.Shelf == shelf && l.Bin == bin &&
                            l.DeletedAt == null);

                        if (exists) { skipped++; continue; }

                        toCreate.Add(new Location
                        {
                            WarehouseId = dto.WarehouseId,
                            Zone = zone,
                            Rack = rack,
                            Shelf = shelf,
                            Bin = bin,
                            LocationType = dto.LocationType,
                            CapacityVolume = dto.CapacityVolume,
                            CapacityWeight = dto.CapacityWeight,
                            Status = "Empty",
                            IsActive = true,
                            CreatedBy = createdBy,
                            CreatedAt = DateTime.UtcNow
                        });
                    }

            if (toCreate.Count == 0)
                throw new InvalidOperationException(
                    $"Tất cả {skipped} vị trí đã tồn tại, không có vị trí mới nào được tạo");

            await _context.Locations.AddRangeAsync(toCreate);
            await _context.SaveChangesAsync();

            return toCreate.Count;
        }

        private static LocationListDTo MapToListDto(Location l) => new()
        {
            Id = l.Id,
            WarehouseId = l.WarehouseId,
            WarehouseName = l.Warehouse?.Name ?? string.Empty,
            FullLocationCode = $"{l.Zone}-{l.Rack}-{l.Shelf}-{l.Bin}",
            Barcode = l.Barcode,
            LocationType = l.LocationType,
            Status = l.Status,
            IsActive = l.IsActive,
            CurrentInventoryCount = l.Inventories?.Count(i => i.QuantityOnHand > 0) ?? 0
        };

        private static LocationDTo MapToDto(Location l) => new()
        {
            Id = l.Id,
            WarehouseId = l.WarehouseId,
            WarehouseName = l.Warehouse?.Name ?? string.Empty,
            Zone = l.Zone,
            Rack = l.Rack,
            Shelf = l.Shelf,
            Bin = l.Bin,
            Barcode = l.Barcode,
            LocationType = l.LocationType,
            CapacityVolume = l.CapacityVolume,
            CapacityWeight = l.CapacityWeight,
            Status = l.Status,
            IsActive = l.IsActive,
            FullLocationCode = $"{l.Zone}-{l.Rack}-{l.Shelf}-{l.Bin}",
            CurrentInventoryCount = l.Inventories?.Count(i => i.QuantityOnHand > 0) ?? 0,
            CreatedAt = l.CreatedAt
        };
    }
}