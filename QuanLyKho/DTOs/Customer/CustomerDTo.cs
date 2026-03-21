using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.Customer
{
    // ── Response ──────────────────────────────────────────────────────────────

    public class CustomerDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? TaxCode { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ContactPerson { get; set; }
        public bool IsActive { get; set; }
        public int OrderCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CustomerListDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ContactPerson { get; set; }
        public bool IsActive { get; set; }
        public int OrderCount { get; set; }
    }

    // ── Request ───────────────────────────────────────────────────────────────

    public class CreateCustomerDto
    {
        [Required(ErrorMessage = "Mã khách hàng không được để trống")]
        [MaxLength(50, ErrorMessage = "Mã khách hàng không quá 50 ký tự")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [MaxLength(200, ErrorMessage = "Tên khách hàng không quá 200 ký tự")]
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
    }

    public class UpdateCustomerDto
    {
        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [MaxLength(200, ErrorMessage = "Tên khách hàng không quá 200 ký tự")]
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
    }

    // ── Query params ──────────────────────────────────────────────────────────

    public class CustomerQueryDto
    {
        public string? Search { get; set; }       // tìm theo Code, Name, Phone
        public bool? IsActive { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}