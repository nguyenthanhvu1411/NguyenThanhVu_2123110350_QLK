using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Locations")]
    [Index(nameof(WarehouseId), nameof(Zone), nameof(Rack), nameof(Shelf), nameof(Bin),
           IsUnique = true, Name = "IX_Locations_Warehouse_Zone_Rack_Shelf_Bin")]
    [Index(nameof(Barcode), IsUnique = true, Name = "IX_Locations_Barcode")]
    public class Location : BaseEntity
    {
        [Required]
        [ForeignKey("Warehouse")]
        public int WarehouseId { get; set; }

        [Required(ErrorMessage = "Khu vực không được để trống")]
        [MaxLength(50, ErrorMessage = "Khu vực không quá 50 ký tự")]
        public string Zone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dãy kệ không được để trống")]
        [MaxLength(50, ErrorMessage = "Dãy kệ không quá 50 ký tự")]
        public string Rack { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tầng kệ không được để trống")]
        [MaxLength(50, ErrorMessage = "Tầng kệ không quá 50 ký tự")]
        public string Shelf { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ô kệ không được để trống")]
        [MaxLength(50, ErrorMessage = "Ô kệ không quá 50 ký tự")]
        public string Bin { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Mã vạch không quá 100 ký tự")]
        public string? Barcode { get; set; }

        [MaxLength(50)]
        public string LocationType { get; set; } = "Storage";

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CapacityVolume { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CapacityWeight { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Empty";

        public bool IsActive { get; set; } = true;
        [NotMapped]
        public string FullLocationCode => $"{Zone}-{Rack}-{Shelf}-{Bin}";
        // Navigation properties
        public virtual Warehouse? Warehouse { get; set; }
        public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    }
}