using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IInventoryRepository : IRepository<Inventory>
    {
        Task<Inventory?> GetByProductLocationBatchAsync(int productId, int locationId, int? batchId);
        Task<int> GetTotalOnHandByProductAsync(int productId);
        Task<IEnumerable<Inventory>> GetAvailableStockByProductAsync(int productId);
    }
}