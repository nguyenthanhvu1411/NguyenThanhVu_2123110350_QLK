using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
namespace QuanLyKho.Entities
{
    [Table("Suppliers")]
    [Index(nameof(Code), IsUnique = true, Name = "IX_Suppliers_Code")]
    public class Supplier : BaseEntity
    {
        [Required(ErrorMessage = "Mã nhà cung cấp không được để trống")]
        [MaxLength(50, ErrorMessage = "Mã nhà cung cấp không quá 50 ký tự")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        [MaxLength(200, ErrorMessage = "Tên nhà cung cấp không quá 200 ký tự")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Mã số thuế không quá 50 ký tự")]
        public string? TaxCode { get; set; }

        [MaxLength(500, ErrorMessage = "Địa chỉ không quá 500 ký tự")]
        public string? Address { get; set; }

        [MaxLength(20, ErrorMessage = "Số điện thoại không quá 20 ký tự")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? Phone { get; set; }

        [MaxLength(100, ErrorMessage = "Email không quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        [MaxLength(100, ErrorMessage = "Người liên hệ không quá 100 ký tự")]
        public string? ContactPerson { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}