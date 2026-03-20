using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(WarehouseDbContext context) : base(context) { }

        public async Task<Order?> GetOrderWithItemsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
        }

        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            return await _dbSet
                .Where(o => o.Status == "Pending" && !o.IsDeleted)
                .OrderBy(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetByReferenceCodeAsync(string referenceCode)
        {
            return await _dbSet
                .FirstOrDefaultAsync(o => o.ReferenceCode == referenceCode && !o.IsDeleted);
        }
    }
}