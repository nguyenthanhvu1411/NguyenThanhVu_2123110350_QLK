using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null);
        Task<IEnumerable<Product>> GetAllWithImagesAsync();
    }
}