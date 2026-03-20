using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Orders")]
    [Index(nameof(OrderNumber), IsUnique = true, Name = "IX_Orders_OrderNumber")]
    [Index(nameof(ReferenceCode), Name = "IX_Orders_ReferenceCode")]
    public class Order : BaseEntity
    {
        [Required(ErrorMessage = "Số đơn hàng không được để trống")]
        [MaxLength(50, ErrorMessage = "Số đơn hàng không quá 50 ký tự")]
        public string OrderNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Loại đơn hàng không được để trống")]
        [MaxLength(20, ErrorMessage = "Loại đơn hàng không quá 20 ký tự")]
        public string OrderType { get; set; } = string.Empty; // PO, SO, TO

        [MaxLength(50, ErrorMessage = "Mã tham chiếu không quá 50 ký tự")]
        public string ReferenceCode { get; set; } = string.Empty;

        [ForeignKey("Warehouse")]
        public int? WarehouseId { get; set; }

        [ForeignKey("Supplier")]
        public int? SupplierId { get; set; }

        [ForeignKey("Customer")]
        public int? CustomerId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpectedDeliveryDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CompletedDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft";

        [MaxLength(20)]
        public string Priority { get; set; } = "Normal";

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalAmount { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "VND";

        // Navigation properties
        public virtual Warehouse? Warehouse { get; set; }
        public virtual Supplier? Supplier { get; set; }
        public virtual Customer? Customer { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}