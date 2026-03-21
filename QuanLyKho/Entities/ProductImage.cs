using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKho.Entities
{
    [Table("ProductImages")]
    public class ProductImage : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsMain { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}