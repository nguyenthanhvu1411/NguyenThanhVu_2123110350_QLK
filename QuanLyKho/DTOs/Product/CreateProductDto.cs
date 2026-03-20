using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.Product
{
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
}