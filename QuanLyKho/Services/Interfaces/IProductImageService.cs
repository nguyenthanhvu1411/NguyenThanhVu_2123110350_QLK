using QuanLyKho.DTOs.ProductImage;

namespace QuanLyKho.Services.Interfaces
{
    public interface IProductImageService
    {
        Task<IEnumerable<ProductImageDto>> GetByProductIdAsync(int productId);
        Task<ProductImageDto> AddAsync(CreateProductImageDto dto, string createdBy);
        Task UpdateAsync(int id, UpdateProductImageDto dto, string updatedBy);
        Task DeleteAsync(int id);
        Task SetMainImageAsync(int productId, int imageId);
        Task DeleteByProductIdAsync(int productId);
    }
}