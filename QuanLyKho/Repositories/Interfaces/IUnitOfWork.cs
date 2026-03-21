using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IInventoryRepository Inventories { get; }
        IOrderRepository Orders { get; }
        ICategoryRepository Categories { get; }
        ICustomerRepository Customers { get; }
        ILocationRepository Locations { get; }
        IProductImageRepository ProductImages { get; }
        Task<int> CompleteAsync();
    }
}