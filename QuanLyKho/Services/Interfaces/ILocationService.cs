using QuanLyKho.DTOs.Location;

namespace QuanLyKho.Services.Interfaces
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationListDTo>> GetAllAsync(LocationQueryDTo query);
        Task<LocationDTo> GetByIdAsync(int id);
        Task<IEnumerable<LocationListDTo>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<LocationListDTo>> GetAvailableAsync(int warehouseId, int limit = 10);
        Task<LocationDTo> CreateAsync(CreateLocationDTo dto, string createdBy);
        Task UpdateAsync(int id, UpdateLocationDTo dto, string updatedBy);
        Task DeleteAsync(int id, string deletedBy);
        Task<int> BulkCreateAsync(BulkCreateLocationDTo dto, string createdBy);
    }
}