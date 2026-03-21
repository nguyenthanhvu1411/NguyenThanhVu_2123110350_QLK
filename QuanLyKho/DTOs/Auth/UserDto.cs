namespace QuanLyKho.DTOs.Auth
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public List<string> Roles { get; set; } = new();
        public int? WarehouseId { get; set; }
        public bool IsActive { get; set; }
    }
}