using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IInventoryRepository Inventories { get; }
        IOrderRepository Orders { get; }
        Task<int> CompleteAsync();
    }
}