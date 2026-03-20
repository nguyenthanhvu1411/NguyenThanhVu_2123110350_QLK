using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("StockMovements")]
    [Index(nameof(ProductId), nameof(CreatedAt), Name = "IX_StockMovements_Product_CreatedAt")]
    public class StockMovement : BaseEntity
    {
        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("FromLocation")]
        public int? FromLocationId { get; set; }

        [ForeignKey("ToLocation")]
        public int? ToLocationId { get; set; }

        [ForeignKey("Batch")]
        public int? BatchId { get; set; }

        [ForeignKey("Order")]
        public int? OrderId { get; set; }

        [ForeignKey("OrderItem")]
        public int? OrderItemId { get; set; }

        [Required(ErrorMessage = "Loại chuyển động không được để trống")]
        [MaxLength(50, ErrorMessage = "Loại chuyển động không quá 50 ký tự")]
        public string MovementType { get; set; } = string.Empty; // Receipt, Issue, Transfer, Adjustment, Count

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        public int QuantityBefore { get; set; }
        public int QuantityAfter { get; set; }

        [MaxLength(100, ErrorMessage = "Số tham chiếu không quá 100 ký tự")]
        public string? ReferenceNumber { get; set; }

        [MaxLength(200, ErrorMessage = "Lý do không quá 200 ký tự")]
        public string? Reason { get; set; }

        [MaxLength(500, ErrorMessage = "Ghi chú không quá 500 ký tự")]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual Location? FromLocation { get; set; }
        public virtual Location? ToLocation { get; set; }
        public virtual Batch? Batch { get; set; }
        public virtual Order? Order { get; set; }
    }
}