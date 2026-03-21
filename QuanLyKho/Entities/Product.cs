using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Products")]
    [Index(nameof(SkuCode), IsUnique = true)]
    [Index(nameof(Barcode), IsUnique = true, Name = "IX_Products_Barcode")]

    public class Product : BaseEntity
    {
        [Required(ErrorMessage = "Mã SKU không được để trống")]
        [MaxLength(50, ErrorMessage = "Mã SKU không quá 50 ký tự")]
        
        public string SkuCode { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Mã vạch không quá 50 ký tự")]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [MaxLength(255, ErrorMessage = "Tên sản phẩm không quá 255 ký tự")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Mô tả không quá 500 ký tự")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Đơn vị tính không được để trống")]
        [MaxLength(20, ErrorMessage = "Đơn vị tính không quá 20 ký tự")]
        public string UnitOfMeasure { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn 0")]
        public decimal? UnitPrice { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho tối thiểu phải lớn hơn hoặc bằng 0")]
        public int MinStockLevel { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho tối đa phải lớn hơn hoặc bằng 0")]
        public int MaxStockLevel { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Category? Category { get; set; }
        public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
        public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    }
}