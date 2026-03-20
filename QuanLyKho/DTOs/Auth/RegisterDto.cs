namespace QuanLyKho.DTOs.Auth
{
    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        /// <summary>Admin | Quản lý kho | Nhân viên kho | Kế toán/Mua hàng</summary>
        public string Role { get; set; } = "Nhân viên kho";
        public int? WarehouseId { get; set; }
    }
}