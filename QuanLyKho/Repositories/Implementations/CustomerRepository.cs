using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;

namespace QuanLyKho.Repositories.Implementations
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(WarehouseDbContext context) : base(context) { }

        public async Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(
            string? search, bool? isActive, int page, int pageSize)
        {
            var query = _context.Customers
                .Include(c => c.Orders)
                .Where(c => c.DeletedAt == null);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c =>
                    c.Code.ToLower().Contains(s) ||
                    c.Name.ToLower().Contains(s) ||
                    (c.Phone != null && c.Phone.Contains(s)) ||
                    (c.Email != null && c.Email.ToLower().Contains(s)));
            }

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Customer?> GetByIdWithOrdersAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.Orders.OrderByDescending(o => o.CreatedAt).Take(10))
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public async Task<Customer?> GetByCodeAsync(string code)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Code == code && c.DeletedAt == null);
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _context.Customers
                .AnyAsync(c =>
                    c.Code == code &&
                    c.DeletedAt == null &&
                    (excludeId == null || c.Id != excludeId));
        }
    }
}