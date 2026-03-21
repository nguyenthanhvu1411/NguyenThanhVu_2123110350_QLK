using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(WarehouseDbContext context) : base(context) { }

        public async Task<IEnumerable<Category>> GetAllWithDetailsAsync()
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .Where(c => c.DeletedAt == null)
                .OrderBy(c => c.ParentId)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories.Where(s => s.DeletedAt == null))
                    .ThenInclude(s => s.Products.Where(p => p.IsActive))
                .Include(c => c.Products.Where(p => p.IsActive))
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public async Task<IEnumerable<Category>> GetTreeAsync()
        {
            // Chỉ lấy root (ParentId == null), load 2 cấp con
            return await _context.Categories
                .Include(c => c.SubCategories.Where(s => s.DeletedAt == null))
                    .ThenInclude(s => s.SubCategories.Where(s2 => s2.DeletedAt == null))
                .Where(c => c.ParentId == null && c.DeletedAt == null)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> NameExistsAsync(string name, int? parentId, int? excludeId = null)
        {
            return await _context.Categories
                .AnyAsync(c =>
                    c.Name == name &&
                    c.ParentId == parentId &&
                    c.DeletedAt == null &&
                    (excludeId == null || c.Id != excludeId));
        }

        public async Task<bool> HasProductsAsync(int id)
        {
            return await _context.Products
                .AnyAsync(p => p.CategoryId == id && p.IsActive);
        }

        public async Task<bool> HasSubCategoriesAsync(int id)
        {
            return await _context.Categories
                .AnyAsync(c => c.ParentId == id && c.DeletedAt == null);
        }
    }
}