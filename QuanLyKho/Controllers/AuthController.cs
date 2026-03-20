using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.Auth;
using QuanLyKho.Entities;
using QuanLyKho.Services.Implementations;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly JwtTokenService _jwtTokenService;

        public static readonly string[] SystemRoles = new[]
        {
            "Admin",
            "Quản lý kho",
            "Nhân viên kho",
            "Kế toán/Mua hàng"
        };

        // Role được phép tự đăng ký (không cần token)
        private static readonly string[] PublicRoles = new[]
        {
            "Nhân viên kho",
            "Kế toán/Mua hàng"
        };

        public AuthController(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            JwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenService = jwtTokenService;
        }

        /// <summary>Seed roles và tài khoản mẫu - chỉ dùng lần đầu</summary>
        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            foreach (var roleName in SystemRoles)
                if (!await _roleManager.RoleExistsAsync(roleName))
                    await _roleManager.CreateAsync(new Role { Name = roleName });

            var results = new List<string>();
            var seedAccounts = new[]
            {
                ("admin",      "Admin@123",      "Administrator",      "Admin"),
                ("manager",    "Manager@123",    "Nguyễn Văn Manager", "Quản lý kho"),
                ("staff",      "Staff@123",      "Trần Thị Staff",     "Nhân viên kho"),
                ("accountant", "Accountant@123", "Lê Văn Accountant",  "Kế toán/Mua hàng"),
            };

            foreach (var (username, password, fullName, role) in seedAccounts)
            {
                if (await _userManager.FindByNameAsync(username) != null)
                {
                    results.Add($"{username} đã tồn tại");
                    continue;
                }
                var user = new User
                {
                    UserName = username,
                    Email = $"{username}@quanlykho.com",
                    FullName = fullName,
                    IsActive = true
                };
                var r = await _userManager.CreateAsync(user, password);
                if (r.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, role);
                    results.Add($"{role}: {username} / {password}");
                }
            }

            return Ok(new { message = "Seed hoàn tất", accounts = results });
        }

        /// <summary>
        /// Tự đăng ký - KHÔNG cần JWT.
        /// Chỉ được chọn role: Nhân viên kho, Kế toán/Mua hàng.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            // Chỉ cho phép tự đăng ký các role thông thường
            if (!PublicRoles.Contains(dto.Role))
                return BadRequest(new
                {
                    message = $"Tự đăng ký chỉ được chọn: {string.Join(", ", PublicRoles)}. " +
                              "Để tạo Admin/Quản lý kho, liên hệ quản trị viên.",
                    allowedRoles = PublicRoles
                });

            if (await _userManager.FindByNameAsync(dto.Username) != null)
                return BadRequest(new { message = $"Username '{dto.Username}' đã tồn tại" });

            if (!string.IsNullOrEmpty(dto.Email) && await _userManager.FindByEmailAsync(dto.Email) != null)
                return BadRequest(new { message = $"Email '{dto.Email}' đã được sử dụng" });

            var user = new User
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName,
                IsActive = true,
                WarehouseId = dto.WarehouseId
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            if (!await _roleManager.RoleExistsAsync(dto.Role))
                await _roleManager.CreateAsync(new Role { Name = dto.Role });

            await _userManager.AddToRoleAsync(user, dto.Role);

            return Ok(new
            {
                message = "Đăng ký thành công",
                user = new
                {
                    id = user.Id,
                    username = user.UserName,
                    fullName = user.FullName,
                    email = user.Email,
                    role = dto.Role
                }
            });
        }

        /// <summary>
        /// Tạo tài khoản bất kỳ role - CHỈ Admin (cần JWT).
        /// </summary>
        [HttpPost("register-admin")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto dto)
        {
            if (!SystemRoles.Contains(dto.Role))
                return BadRequest(new { message = "Role không hợp lệ", validRoles = SystemRoles });

            if (await _userManager.FindByNameAsync(dto.Username) != null)
                return BadRequest(new { message = $"Username '{dto.Username}' đã tồn tại" });

            if (!string.IsNullOrEmpty(dto.Email) && await _userManager.FindByEmailAsync(dto.Email) != null)
                return BadRequest(new { message = $"Email '{dto.Email}' đã được sử dụng" });

            var user = new User
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName,
                IsActive = true,
                WarehouseId = dto.WarehouseId
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            if (!await _roleManager.RoleExistsAsync(dto.Role))
                await _roleManager.CreateAsync(new Role { Name = dto.Role });

            await _userManager.AddToRoleAsync(user, dto.Role);

            return Ok(new
            {
                message = "Tạo tài khoản thành công",
                user = new { id = user.Id, username = user.UserName, fullName = user.FullName, role = dto.Role }
            });
        }

        /// <summary>Đăng nhập - trả về JWT token</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Username và Password không được để trống" });

            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null)
                return Unauthorized(new { message = "Tài khoản không tồn tại" });

            if (!user.IsActive)
                return Unauthorized(new { message = "Tài khoản đã bị vô hiệu hóa" });

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized(new { message = "Mật khẩu không đúng" });

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtTokenService.GenerateToken(user, roles);

            return Ok(new
            {
                token,
                expiresAt = DateTime.UtcNow.AddHours(8),
                user = new
                {
                    id = user.Id,
                    username = user.UserName,
                    fullName = user.FullName,
                    email = user.Email,
                    roles,
                    warehouseId = user.WarehouseId
                }
            });
        }

        /// <summary>User tự đổi mật khẩu - cần JWT</summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return Unauthorized();

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            return Ok(new { message = "Đổi mật khẩu thành công" });
        }

        /// <summary>Thông tin người dùng đang đăng nhập - cần JWT</summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMe()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                id = user.Id,
                username = user.UserName,
                fullName = user.FullName,
                email = user.Email,
                roles,
                warehouseId = user.WarehouseId,
                isActive = user.IsActive
            });
        }

        /// <summary>Danh sách tài khoản - chỉ Admin</summary>
        [HttpGet("users")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult GetUsers()
        {
            var users = _userManager.Users
                .Select(u => new { u.Id, u.UserName, u.FullName, u.Email, u.WarehouseId, u.IsActive })
                .ToList();
            return Ok(users);
        }

        /// <summary>Vô hiệu hóa tài khoản - chỉ Admin</summary>
        [HttpPut("users/{id}/deactivate")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản" });

            if (User.FindFirst(ClaimTypes.NameIdentifier)?.Value == id.ToString())
                return BadRequest(new { message = "Không thể vô hiệu hóa chính mình" });

            user.IsActive = false;
            await _userManager.UpdateAsync(user);
            return Ok(new { message = $"Đã vô hiệu hóa '{user.UserName}'" });
        }

        /// <summary>Kích hoạt lại tài khoản - chỉ Admin</summary>
        [HttpPut("users/{id}/activate")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản" });

            user.IsActive = true;
            await _userManager.UpdateAsync(user);
            return Ok(new { message = $"Đã kích hoạt '{user.UserName}'" });
        }

        /// <summary>Admin reset mật khẩu cho user - chỉ Admin</summary>
        [HttpPost("users/{id}/reset-password")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản" });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            return Ok(new { message = $"Đã reset mật khẩu cho '{user.UserName}'" });
        }
    }
}