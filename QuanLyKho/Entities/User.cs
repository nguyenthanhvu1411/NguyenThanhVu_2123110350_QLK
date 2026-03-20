using Microsoft.AspNetCore.Identity;

namespace QuanLyKho.Entities
{
    public class User : IdentityUser<int>
    {
        public string? FullName { get; set; }
        public int? WarehouseId { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Warehouse? Warehouse { get; set; }
    }
}