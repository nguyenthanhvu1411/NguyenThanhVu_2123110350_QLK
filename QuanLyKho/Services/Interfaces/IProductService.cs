using QuanLyKho.DTOs.Product;

namespace QuanLyKho.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy);
        Task UpdateAsync(int id, UpdateProductDto dto, string updatedBy);
        Task DeleteAsync(int id);
    }
}