using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.AspNetCore.Identity;

#nullable disable

namespace QuanLyKho.Migrations
{
    public partial class SeedRolesAndUsers : Migration
    {
        private const string SecurityStamp = "STATIC_SEED_STAMP_V1";

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var hasher = new PasswordHasher<object>();
            string HashPassword(string password) => hasher.HashPassword(null!, password);

            // =====================
            // 1. SEED ROLES
            // =====================
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
                values: new object[,]
                {
                    { 1, "Admin",             "ADMIN",             Guid.NewGuid().ToString() },
                    { 2, "Quản lý kho",       "QUẢN LÝ KHO",       Guid.NewGuid().ToString() },
                    { 3, "Nhân viên kho",     "NHÂN VIÊN KHO",     Guid.NewGuid().ToString() },
                    { 4, "Kế toán/Mua hàng",  "KẾ TOÁN/MUA HÀNG",  Guid.NewGuid().ToString() },
                }
            );

            // =====================
            // 2. SEED USERS
            // =====================
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[]
                {
                    "Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail",
                    "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp",
                    "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled",
                    "LockoutEnd", "LockoutEnabled", "AccessFailedCount",
                    "FullName", "WarehouseId", "IsActive"
                },
                values: new object[,]
                {
                    {
                        1, "admin", "ADMIN",
                        "admin@quanlykho.com", "ADMIN@QUANLYKHO.COM",
                        true, HashPassword("Admin@123"), SecurityStamp, Guid.NewGuid().ToString(),
                        null, false, false, null, true, 0,
                        "Administrator", null, true
                    },
                    {
                        2, "manager", "MANAGER",
                        "manager@quanlykho.com", "MANAGER@QUANLYKHO.COM",
                        true, HashPassword("Manager@123"), SecurityStamp, Guid.NewGuid().ToString(),
                        null, false, false, null, true, 0,
                        "Nguyễn Văn Manager", null, true
                    },
                    {
                        3, "staff", "STAFF",
                        "staff@quanlykho.com", "STAFF@QUANLYKHO.COM",
                        true, HashPassword("Staff@123"), SecurityStamp, Guid.NewGuid().ToString(),
                        null, false, false, null, true, 0,
                        "Trần Thị Staff", null, true
                    },
                    {
                        4, "accountant", "ACCOUNTANT",
                        "accountant@quanlykho.com", "ACCOUNTANT@QUANLYKHO.COM",
                        true, HashPassword("Accountant@123"), SecurityStamp, Guid.NewGuid().ToString(),
                        null, false, false, null, true, 0,
                        "Lê Văn Accountant", null, true
                    },
                }
            );

            // =====================
            // 3. SEED USER ROLES
            // =====================
            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[] { 1, 1 });
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[] { 2, 2 });
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[] { 3, 3 });
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData("AspNetUsers", "Id", 1);
            migrationBuilder.DeleteData("AspNetUsers", "Id", 2);
            migrationBuilder.DeleteData("AspNetUsers", "Id", 3);
            migrationBuilder.DeleteData("AspNetUsers", "Id", 4);

            migrationBuilder.DeleteData("AspNetRoles", "Id", 1);
            migrationBuilder.DeleteData("AspNetRoles", "Id", 2);
            migrationBuilder.DeleteData("AspNetRoles", "Id", 3);
            migrationBuilder.DeleteData("AspNetRoles", "Id", 4);
        }
    }
}