using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Inventories")]
    [Index(nameof(ProductId), nameof(LocationId), nameof(BatchId),
           IsUnique = true, Name = "IX_Inventories_Product_Location_Batch")]
    public class Inventory : BaseEntity
    {
        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Required]
        [ForeignKey("Location")]
        public int LocationId { get; set; }

        [ForeignKey("Batch")]
        public int? BatchId { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn phải lớn hơn hoặc bằng 0")]
        public int QuantityOnHand { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng đã phân bổ phải lớn hơn hoặc bằng 0")]
        public int QuantityAllocated { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng đang chuyển phải lớn hơn hoặc bằng 0")]
        public int QuantityInTransit { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng cách ly phải lớn hơn hoặc bằng 0")]
        public int QuantityQuarantine { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng hỏng phải lớn hơn hoặc bằng 0")]
        public int QuantityDamaged { get; set; }

        [Display(Name = "Lần cuối kiểm")]
        public DateTime? LastCountedAt { get; set; }

        [MaxLength(50)]
        public string? LastCountedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        // Not mapped - computed property
        [NotMapped]
        public int QuantityAvailable => QuantityOnHand - QuantityAllocated;

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual Location? Location { get; set; }
        public virtual Batch? Batch { get; set; }
    }
}