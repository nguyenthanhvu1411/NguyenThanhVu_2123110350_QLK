using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKho.Entities
{
    [Table("OrderItems")]
    public class OrderItem : BaseEntity
    {
        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("Batch")]
        public int? BatchId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng dự kiến phải lớn hơn 0")]
        public int ExpectedQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng thực tế phải lớn hơn hoặc bằng 0")]
        public int ActualQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? PickedQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? PackedQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? ShippedQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitPrice { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100, ErrorMessage = "Chiết khấu phải từ 0-100%")]
        public decimal? DiscountPercentage { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100, ErrorMessage = "Thuế phải từ 0-100%")]
        public decimal? TaxPercentage { get; set; }

        [MaxLength(50)]
        public string LineStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Order? Order { get; set; }
        public virtual Product? Product { get; set; }
        public virtual Batch? Batch { get; set; }
    }
}