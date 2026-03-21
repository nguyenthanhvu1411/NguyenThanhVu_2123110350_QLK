using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using QuanLyKho.DTOs.Customer;
using QuanLyKho.Entities;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly WarehouseDbContext _context;

        public CustomerService(WarehouseDbContext context)
        {
            _context = context;
        }

        // ── GET ALL (phân trang + tìm kiếm) ──────────────────────────────────

        public async Task<IEnumerable<CustomerListDto>> GetAllAsync(CustomerQueryDto query)
        {
            var q = _context.Customers
                .Include(c => c.Orders)
                .Where(c => c.DeletedAt == null);

            // Tìm kiếm theo Code, Name, Phone, Email
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim().ToLower();
                q = q.Where(c =>
                    c.Code.ToLower().Contains(s) ||
                    c.Name.ToLower().Contains(s) ||
                    (c.Phone != null && c.Phone.Contains(s)) ||
                    (c.Email != null && c.Email.ToLower().Contains(s)));
            }

            if (query.IsActive.HasValue)
                q = q.Where(c => c.IsActive == query.IsActive.Value);

            var customers = await q
                .OrderBy(c => c.Name)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return customers.Select(MapToListDto);
        }

        // ── GET BY ID ─────────────────────────────────────────────────────────

        public async Task<CustomerDto> GetByIdAsync(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Orders.OrderByDescending(o => o.CreatedAt).Take(10))
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (customer == null)
                throw new KeyNotFoundException($"Không tìm thấy khách hàng Id={id}");

            return MapToDto(customer);
        }

        // ── CREATE ────────────────────────────────────────────────────────────

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, string createdBy)
        {
            // Chuẩn hóa Code: uppercase, trim
            var code = dto.Code.Trim().ToUpper();

            var codeExists = await _context.Customers
                .AnyAsync(c => c.Code == code && c.DeletedAt == null);
            if (codeExists)
                throw new InvalidOperationException($"Mã khách hàng '{code}' đã tồn tại");

            var customer = new Customer
            {
                Code = code,
                Name = dto.Name.Trim(),
                TaxCode = dto.TaxCode?.Trim(),
                Address = dto.Address?.Trim(),
                Phone = dto.Phone?.Trim(),
                Email = dto.Email?.Trim().ToLower(),
                ContactPerson = dto.ContactPerson?.Trim(),
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(customer.Id);
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        public async Task UpdateAsync(int id, UpdateCustomerDto dto, string updatedBy)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (customer == null)
                throw new KeyNotFoundException($"Không tìm thấy khách hàng Id={id}");

            customer.Name = dto.Name.Trim();
            customer.TaxCode = dto.TaxCode?.Trim();
            customer.Address = dto.Address?.Trim();
            customer.Phone = dto.Phone?.Trim();
            customer.Email = dto.Email?.Trim().ToLower();
            customer.ContactPerson = dto.ContactPerson?.Trim();
            customer.IsActive = dto.IsActive;
            customer.UpdatedBy = updatedBy;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // ── DELETE (soft) ─────────────────────────────────────────────────────

        public async Task DeleteAsync(int id, string deletedBy)
        {
            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (customer == null)
                throw new KeyNotFoundException($"Không tìm thấy khách hàng Id={id}");

            // Không xóa nếu còn đơn hàng chưa hoàn thành
            var hasActiveOrders = customer.Orders
                .Any(o => o.Status != "Completed" && o.Status != "Cancelled");
            if (hasActiveOrders)
                throw new InvalidOperationException(
                    "Không thể xóa khách hàng đang có đơn hàng chưa hoàn thành");

            customer.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // ── TOGGLE ACTIVE ─────────────────────────────────────────────────────

        public async Task<bool> ToggleActiveAsync(int id, string updatedBy)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (customer == null)
                throw new KeyNotFoundException($"Không tìm thấy khách hàng Id={id}");

            customer.IsActive = !customer.IsActive;
            customer.UpdatedBy = updatedBy;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return customer.IsActive;
        }

        // ── Private mappers ───────────────────────────────────────────────────

        private static CustomerListDto MapToListDto(Customer c) => new()
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Phone = c.Phone,
            Email = c.Email,
            ContactPerson = c.ContactPerson,
            IsActive = c.IsActive,
            OrderCount = c.Orders?.Count ?? 0
        };

        private static CustomerDto MapToDto(Customer c) => new()
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            TaxCode = c.TaxCode,
            Address = c.Address,
            Phone = c.Phone,
            Email = c.Email,
            ContactPerson = c.ContactPerson,
            IsActive = c.IsActive,
            OrderCount = c.Orders?.Count ?? 0,
            CreatedAt = c.CreatedAt
        };
    }
}