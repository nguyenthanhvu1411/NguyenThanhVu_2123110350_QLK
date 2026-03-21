using QuanLyKho.Entities;
namespace QuanLyKho.Repositories.Interfaces
{
    // ── Location ──────────────────────────────────────────────────────────────

    public interface ILocationRepository : IRepository<Location>
    {
        /// <summary>Tìm kiếm + phân trang + filter</summary>
        Task<(IEnumerable<Location> Items, int Total)> GetPagedAsync(
            int? warehouseId, string? zone, string? status,
            string? locationType, bool? isActive, string? search,
            int page, int pageSize);

        /// <summary>Lấy chi tiết kèm Warehouse và Inventories hiện tại</summary>
        Task<Location?> GetByIdWithDetailsAsync(int id);

        /// <summary>Lấy tất cả location của một kho (dùng cho dropdown)</summary>
        Task<IEnumerable<Location>> GetByWarehouseIdAsync(int warehouseId, bool activeOnly = true);

        /// <summary>Tìm location trống phù hợp theo kho (gợi ý put-away)</summary>
        Task<IEnumerable<Location>> GetAvailableLocationsAsync(int warehouseId, int limit = 10);

        /// <summary>Kiểm tra Zone-Rack-Shelf-Bin đã tồn tại trong kho chưa</summary>
        Task<bool> LocationExistsAsync(int warehouseId, string zone, string rack, string shelf, string bin, int? excludeId = null);

        /// <summary>Kiểm tra Barcode đã tồn tại chưa</summary>
        Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null);

        /// <summary>Kiểm tra location có inventory đang lưu trữ không (trước khi xóa/disable)</summary>
        Task<bool> HasActiveInventoryAsync(int id);

        /// <summary>Cập nhật Status của location (Empty/Occupied/Reserved/Disabled)</summary>
        Task UpdateStatusAsync(int id, string status);

        /// <summary>Tạo nhiều location cùng lúc (bulk create)</summary>
        Task<int> BulkCreateAsync(IEnumerable<Location> locations);
    }
}
