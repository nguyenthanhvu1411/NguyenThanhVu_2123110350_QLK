using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface IProductImageRepository : IRepository<ProductImage>
    {
        Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);
        Task<ProductImage?> GetMainImageAsync(int productId);
        Task SetMainImageAsync(int productId, int imageId);
        Task DeleteByProductIdAsync(int productId);
    }
}