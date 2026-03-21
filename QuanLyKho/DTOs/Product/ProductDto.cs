using QuanLyKho.DTOs.ProductImage;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string SkuCode { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? UnitPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public List<ProductImageDto> ProductImages { get; set; } = new();
    }
    public class CreateProductDto
    {
        [Required, MaxLength(50)]
        public string SkuCode { get; set; }

        [MaxLength(50)]
        public string Barcode { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required, MaxLength(20)]
        public string UnitOfMeasure { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int MinStockLevel { get; set; }

        [Range(0, int.MaxValue)]
        public int MaxStockLevel { get; set; }

        public bool IsActive { get; set; } = true;
    }
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "Mã SKU không được để trống")]
        [MaxLength(50, ErrorMessage = "Mã SKU không quá 50 ký tự")]
        public string SkuCode { get; set; }

        [MaxLength(50, ErrorMessage = "Mã vạch không quá 50 ký tự")]
        public string Barcode { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [MaxLength(255, ErrorMessage = "Tên sản phẩm không quá 255 ký tự")]
        public string Name { get; set; }

        [MaxLength(500, ErrorMessage = "Mô tả không quá 500 ký tự")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Đơn vị tính không được để trống")]
        [MaxLength(20, ErrorMessage = "Đơn vị tính không quá 20 ký tự")]
        public string UnitOfMeasure { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0")]
        public decimal? UnitPrice { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho tối thiểu phải lớn hơn hoặc bằng 0")]
        public int MinStockLevel { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho tối đa phải lớn hơn hoặc bằng 0")]
        public int MaxStockLevel { get; set; }

        public bool IsActive { get; set; }
        
    }
}