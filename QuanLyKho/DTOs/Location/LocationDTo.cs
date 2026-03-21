using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.Location
{
    // ── Response ──────────────────────────────────────────────────────────────

    public class LocationDTo
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string Rack { get; set; } = string.Empty;
        public string Shelf { get; set; } = string.Empty;
        public string Bin { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string LocationType { get; set; } = "Storage";
        public decimal? CapacityVolume { get; set; }
        public decimal? CapacityWeight { get; set; }
        public string Status { get; set; } = "Empty";
        public bool IsActive { get; set; }
        public string FullLocationCode { get; set; } = string.Empty;
        public int CurrentInventoryCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LocationListDTo
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public string FullLocationCode { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string LocationType { get; set; } = "Storage";
        public string Status { get; set; } = "Empty";
        public bool IsActive { get; set; }
        public int CurrentInventoryCount { get; set; }
    }

    // ── Request ───────────────────────────────────────────────────────────────

    public class CreateLocationDTo
    {
        [Required(ErrorMessage = "Kho không được để trống")]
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

        [Range(0, double.MaxValue, ErrorMessage = "Thể tích phải lớn hơn 0")]
        public decimal? CapacityVolume { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Tải trọng phải lớn hơn 0")]
        public decimal? CapacityWeight { get; set; }
    }

    public class UpdateLocationDTo
    {
        [MaxLength(100, ErrorMessage = "Mã vạch không quá 100 ký tự")]
        public string? Barcode { get; set; }

        [MaxLength(50)]
        public string LocationType { get; set; } = "Storage";

        [Range(0, double.MaxValue)]
        public decimal? CapacityVolume { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? CapacityWeight { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Empty";

        public bool IsActive { get; set; } = true;
    }

    // ── Bulk create ───────────────────────────────────────────────────────────

    /// <summary>Tạo nhiều Location theo dải (ví dụ: Zone A, Rack 1-5, Shelf 1-3, Bin 1-10)</summary>
    public class BulkCreateLocationDTo
    {
        [Required]
        public int WarehouseId { get; set; }

        [Required, MaxLength(50)]
        public string Zone { get; set; } = string.Empty;

        [Required] public int RackFrom { get; set; } = 1;
        [Required] public int RackTo { get; set; } = 1;

        [Required] public int ShelfFrom { get; set; } = 1;
        [Required] public int ShelfTo { get; set; } = 1;

        [Required] public int BinFrom { get; set; } = 1;
        [Required] public int BinTo { get; set; } = 1;

        public string LocationType { get; set; } = "Storage";
        public decimal? CapacityVolume { get; set; }
        public decimal? CapacityWeight { get; set; }
    }

    // ── Query params ──────────────────────────────────────────────────────────

    public class LocationQueryDTo
    {
        public int? WarehouseId { get; set; }
        public string? Zone { get; set; }
        public string? Status { get; set; }      // Empty | Occupied | Reserved | Disabled
        public string? LocationType { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }       // tìm theo FullLocationCode, Barcode
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}