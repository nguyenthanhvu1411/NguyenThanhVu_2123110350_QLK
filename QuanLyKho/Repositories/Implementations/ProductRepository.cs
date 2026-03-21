using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(WarehouseDbContext context) : base(context) { }

        public async Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null)
        {
            var query = _dbSet.Where(p => p.SkuCode == sku && !p.IsDeleted);
            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId.Value);
            return !await query.AnyAsync();
        }
        public async Task<IEnumerable<Product>> GetAllWithImagesAsync()
        {
            return await _dbSet.Include(p => p.ProductImages).ToListAsync();
        }
    }


}