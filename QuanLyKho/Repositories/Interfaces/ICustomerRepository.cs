using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        /// <summary>Tìm kiếm + phân trang, kèm OrderCount</summary>
        Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(
            string? search, bool? isActive, int page, int pageSize);

        /// <summary>Lấy chi tiết kèm danh sách Orders gần nhất</summary>
        Task<Customer?> GetByIdWithOrdersAsync(int id);

        /// <summary>Tìm theo Code (unique)</summary>
        Task<Customer?> GetByCodeAsync(string code);

        /// <summary>Kiểm tra Code đã tồn tại chưa (khi tạo/sửa)</summary>
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    }
}