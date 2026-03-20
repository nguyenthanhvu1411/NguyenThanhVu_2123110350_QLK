using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class InventoryRepository : Repository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(WarehouseDbContext context) : base(context) { }

        public async Task<Inventory?> GetByProductLocationBatchAsync(int productId, int locationId, int? batchId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(i => i.ProductId == productId && i.LocationId == locationId && i.BatchId == batchId);
        }

        public async Task<int> GetTotalOnHandByProductAsync(int productId)
        {
            return await _dbSet
                .Where(i => i.ProductId == productId && !i.IsDeleted)
                .SumAsync(i => i.QuantityOnHand);
        }

        public async Task<IEnumerable<Inventory>> GetAvailableStockByProductAsync(int productId)
        {
            return await _dbSet
                .Where(i => i.ProductId == productId && !i.IsDeleted && i.QuantityOnHand > 0)
                .OrderBy(i => i.Batch != null ? i.Batch.ReceivedDate : DateTime.MaxValue) // FIFO
                .ToListAsync();
        }
    }
}