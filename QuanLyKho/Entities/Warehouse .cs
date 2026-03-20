using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Warehouses")]
    [Index(nameof(Code), IsUnique = true, Name = "IX_Warehouses_Code")]
    public class Warehouse : BaseEntity
    {
        [Required(ErrorMessage = "Mã kho không được để trống")]
        [MaxLength(50, ErrorMessage = "Mã kho không quá 50 ký tự")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên kho không được để trống")]
        [MaxLength(200, ErrorMessage = "Tên kho không quá 200 ký tự")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Địa chỉ không quá 500 ký tự")]
        public string? Address { get; set; }

        [MaxLength(100, ErrorMessage = "Thành phố không quá 100 ký tự")]
        public string? City { get; set; }

        [MaxLength(100, ErrorMessage = "Quốc gia không quá 100 ký tự")]
        public string? Country { get; set; }

        [MaxLength(20, ErrorMessage = "Số điện thoại không quá 20 ký tự")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? Phone { get; set; }

        [MaxLength(100, ErrorMessage = "Email không quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        public int? ManagerId { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}