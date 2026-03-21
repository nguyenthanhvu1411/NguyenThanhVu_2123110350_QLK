using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.Category
{
    // ── Response ──────────────────────────────────────────────────────────────

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int ProductCount { get; set; }
        public List<CategoryDto> SubCategories { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int ProductCount { get; set; }
        public int SubCategoryCount { get; set; }
    }

    // ── Request ───────────────────────────────────────────────────────────────

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(100, ErrorMessage = "Tên danh mục không quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "Mô tả không quá 255 ký tự")]
        public string? Description { get; set; }

        public int? ParentId { get; set; }
    }

    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(100, ErrorMessage = "Tên danh mục không quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "Mô tả không quá 255 ký tự")]
        public string? Description { get; set; }

        public int? ParentId { get; set; }
    }
}