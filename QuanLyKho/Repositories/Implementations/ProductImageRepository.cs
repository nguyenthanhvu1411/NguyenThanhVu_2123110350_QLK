using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class ProductImageRepository : Repository<ProductImage>, IProductImageRepository
    {
        public ProductImageRepository(WarehouseDbContext context) : base(context) { }

        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
        {
            return await _dbSet
                .Where(pi => pi.ProductId == productId && !pi.IsDeleted)
                .OrderBy(pi => pi.SortOrder)
                .ToListAsync();
        }

        public async Task<ProductImage?> GetMainImageAsync(int productId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(pi => pi.ProductId == productId && pi.IsMain && !pi.IsDeleted);
        }

        public async Task SetMainImageAsync(int productId, int imageId)
        {
            // Reset main flag for all images of product
            var images = await _dbSet.Where(pi => pi.ProductId == productId && !pi.IsDeleted).ToListAsync();
            foreach (var img in images)
            {
                img.IsMain = (img.Id == imageId);
            }
            _dbSet.UpdateRange(images);
        }

        public async Task DeleteByProductIdAsync(int productId)
        {
            var images = await _dbSet.Where(pi => pi.ProductId == productId && !pi.IsDeleted).ToListAsync();
            foreach (var img in images)
            {
                img.IsDeleted = true;
                img.DeletedAt = DateTime.UtcNow;
            }
            _dbSet.UpdateRange(images);
        }
    }
}