using QuanLyKho.Entities;

namespace QuanLyKho.Repositories.Interfaces
{
    // ── Category ──────────────────────────────────────────────────────────────

    public interface ICategoryRepository : IRepository<Category>
    {
        /// <summary>Lấy danh mục kèm SubCategories và số lượng sản phẩm</summary>
        Task<IEnumerable<Category>> GetAllWithDetailsAsync();

        /// <summary>Lấy một danh mục kèm đầy đủ cây con và products</summary>
        Task<Category?> GetByIdWithDetailsAsync(int id);

        /// <summary>Lấy cây danh mục (chỉ root, eager load SubCategories đệ quy 2 cấp)</summary>
        Task<IEnumerable<Category>> GetTreeAsync();

        /// <summary>Kiểm tra tên đã tồn tại trong cùng ParentId chưa (tránh trùng tên anh em)</summary>
        Task<bool> NameExistsAsync(string name, int? parentId, int? excludeId = null);

        /// <summary>Kiểm tra danh mục có sản phẩm con không (trước khi xóa)</summary>
        Task<bool> HasProductsAsync(int id);

        /// <summary>Kiểm tra danh mục có danh mục con không</summary>
        Task<bool> HasSubCategoriesAsync(int id);
    }
}