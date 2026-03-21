using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.DTOs.Category;
using QuanLyKho.Entities;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly WarehouseDbContext _context;

        public CategoryService(WarehouseDbContext context)
        {
            _context = context;
        }

        // ── GET ALL (danh sách phẳng) ─────────────────────────────────────────

        public async Task<IEnumerable<CategoryListDto>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .Where(c => c.DeletedAt == null)
                .OrderBy(c => c.ParentId)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToListDto);
        }

        // ── GET TREE (cây phân cấp root → con → cháu) ────────────────────────

        public async Task<IEnumerable<CategoryDto>> GetTreeAsync()
        {
            var roots = await _context.Categories
                .Include(c => c.SubCategories.Where(s => s.DeletedAt == null))
                    .ThenInclude(s => s.SubCategories.Where(s2 => s2.DeletedAt == null))
                        .ThenInclude(s2 => s2.Products.Where(p => p.IsActive))
                .Include(c => c.SubCategories.Where(s => s.DeletedAt == null))
                    .ThenInclude(s => s.Products.Where(p => p.IsActive))
                .Include(c => c.Products.Where(p => p.IsActive))
                .Where(c => c.ParentId == null && c.DeletedAt == null)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return roots.Select(MapToDto);
        }

        // ── GET BY ID ─────────────────────────────────────────────────────────

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories.Where(s => s.DeletedAt == null))
                    .ThenInclude(s => s.Products.Where(p => p.IsActive))
                .Include(c => c.Products.Where(p => p.IsActive))
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (category == null)
                throw new KeyNotFoundException($"Không tìm thấy danh mục Id={id}");

            return MapToDto(category);
        }

        // ── CREATE ────────────────────────────────────────────────────────────

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, string createdBy)
        {
            // Validate ParentId tồn tại
            if (dto.ParentId.HasValue)
            {
                var parent = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Id == dto.ParentId && c.DeletedAt == null);
                if (parent == null)
                    throw new InvalidOperationException(
                        $"Danh mục cha Id={dto.ParentId} không tồn tại");
            }

            // Validate tên không trùng trong cùng cấp
            var nameExists = await _context.Categories.AnyAsync(c =>
                c.Name == dto.Name &&
                c.ParentId == dto.ParentId &&
                c.DeletedAt == null);

            if (nameExists)
                throw new InvalidOperationException(
                    $"Tên danh mục '{dto.Name}' đã tồn tại trong cùng cấp");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                ParentId = dto.ParentId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(category.Id);
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        public async Task UpdateAsync(int id, UpdateCategoryDto dto, string updatedBy)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (category == null)
                throw new KeyNotFoundException($"Không tìm thấy danh mục Id={id}");

            // Không cho set ParentId = chính nó
            if (dto.ParentId == id)
                throw new InvalidOperationException("Danh mục không thể là cha của chính nó");

            // Validate ParentId tồn tại
            if (dto.ParentId.HasValue)
            {
                var parent = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Id == dto.ParentId && c.DeletedAt == null);
                if (parent == null)
                    throw new InvalidOperationException(
                        $"Danh mục cha Id={dto.ParentId} không tồn tại");
            }

            // Validate tên không trùng (bỏ qua chính nó)
            var nameExists = await _context.Categories.AnyAsync(c =>
                c.Name == dto.Name &&
                c.ParentId == dto.ParentId &&
                c.DeletedAt == null &&
                c.Id != id);

            if (nameExists)
                throw new InvalidOperationException(
                    $"Tên danh mục '{dto.Name}' đã tồn tại trong cùng cấp");

            category.Name = dto.Name.Trim();
            category.Description = dto.Description?.Trim();
            category.ParentId = dto.ParentId;
            category.UpdatedBy = updatedBy;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // ── DELETE (soft) ─────────────────────────────────────────────────────

        public async Task DeleteAsync(int id, string deletedBy)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (category == null)
                throw new KeyNotFoundException($"Không tìm thấy danh mục Id={id}");

            // Không xóa nếu còn sản phẩm đang active
            var hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id && p.IsActive);
            if (hasProducts)
                throw new InvalidOperationException(
                    "Không thể xóa danh mục đang có sản phẩm. " +
                    "Vui lòng chuyển sản phẩm sang danh mục khác trước.");

            // Không xóa nếu còn danh mục con
            var hasChildren = await _context.Categories
                .AnyAsync(c => c.ParentId == id && c.DeletedAt == null);
            if (hasChildren)
                throw new InvalidOperationException(
                    "Không thể xóa danh mục đang có danh mục con. " +
                    "Vui lòng xóa danh mục con trước.");

            category.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // ── Private mappers ───────────────────────────────────────────────────

        private static CategoryListDto MapToListDto(Category c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ParentId = c.ParentId,
            ParentName = c.ParentCategory?.Name,
            ProductCount = c.Products?.Count(p => p.IsActive) ?? 0,
            SubCategoryCount = c.SubCategories?.Count(s => s.DeletedAt == null) ?? 0
        };

        private static CategoryDto MapToDto(Category c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ParentId = c.ParentId,
            ParentName = c.ParentCategory?.Name,
            ProductCount = c.Products?.Count(p => p.IsActive) ?? 0,
            CreatedAt = c.CreatedAt,
            SubCategories = c.SubCategories?
                .Where(s => s.DeletedAt == null)
                .OrderBy(s => s.Name)
                .Select(MapToDto)
                .ToList() ?? new List<CategoryDto>()
        };
    }
}