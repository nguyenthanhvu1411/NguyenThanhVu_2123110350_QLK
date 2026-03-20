using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> GetOrderWithItemsAsync(int orderId);
        Task<IEnumerable<Order>> GetPendingOrdersAsync();
        Task<Order?> GetByReferenceCodeAsync(string referenceCode);
    }
}