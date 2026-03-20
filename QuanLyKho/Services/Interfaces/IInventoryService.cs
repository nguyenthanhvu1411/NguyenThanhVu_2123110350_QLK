using QuanLyKho.DTOs.Inventory;

namespace QuanLyKho.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryDto>> GetAllAsync();
        Task<InventoryDto> GetByIdAsync(int id);
    }
}