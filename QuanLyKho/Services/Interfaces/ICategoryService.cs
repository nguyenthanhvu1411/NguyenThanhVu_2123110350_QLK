using QuanLyKho.DTOs.Category;

namespace QuanLyKho.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryListDto>> GetAllAsync();
        Task<IEnumerable<CategoryDto>> GetTreeAsync();
        Task<CategoryDto> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto, string createdBy);
        Task UpdateAsync(int id, UpdateCategoryDto dto, string updatedBy);
        Task DeleteAsync(int id, string deletedBy);
    }
}