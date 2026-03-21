using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.Auth;
using QuanLyKho.Services.Interfaces;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public static readonly string[] SystemRoles = new[]
        {
            "Admin",
            "Quản lý kho",
            "Nhân viên kho",
            "Kế toán/Mua hàng"
        };

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Lấy IP và User-Agent từ request
        private string GetIpAddress() =>
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        private string GetUserAgent() =>
            HttpContext.Request.Headers["User-Agent"].ToString();
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Auth controller is working");
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto, GetIpAddress());
            if (!result.Success)
                return BadRequest(new { message = result.Message, errors = result.Errors });

            return Ok(new
            {
                message = "Đăng ký thành công",
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresAt = result.ExpiresAt,
                user = result.User
            });
        }

        [HttpPost("register-admin")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto dto)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _authService.RegisterByAdminAsync(dto, adminId);
            if (!result.Success)
                return BadRequest(new { message = result.Message, errors = result.Errors });

            return Ok(new
            {
                message = "Tạo tài khoản thành công",
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresAt = result.ExpiresAt,
                user = result.User
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto, GetIpAddress(), GetUserAgent());
            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new
            {
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresAt = result.ExpiresAt,
                user = result.User
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto.RefreshToken, GetIpAddress());
            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new
            {
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresAt = result.ExpiresAt
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _authService.LogoutAsync(userId, dto.RefreshToken);
            return Ok(new { message = "Đăng xuất thành công" });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _authService.ChangePasswordAsync(userId, dto);
            if (!result.Success)
                return BadRequest(new { message = result.Message, errors = result.Errors });

            return Ok(new
            {
                message = "Đổi mật khẩu thành công",
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresAt = result.ExpiresAt
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var success = await _authService.ForgotPasswordAsync(dto);
            // Luôn trả về OK để không leak thông tin
            return Ok(new { message = "Nếu email tồn tại, hướng dẫn đặt lại mật khẩu sẽ được gửi." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            if (!result.Success)
                return BadRequest(new { message = result.Message, errors = result.Errors });

            return Ok(new { message = "Mật khẩu đã được thay đổi thành công" });
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMe()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _authService.GetCurrentUserAsync(userId);
            if (user == null)
                return Unauthorized();
            return Ok(user);
        }

        [HttpGet("users")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _authService.GetUsersAsync();
            return Ok(users);
        }

        [HttpPut("users/{id}/deactivate")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _authService.DeactivateUserAsync(id, currentUserId);
            if (!success)
                return BadRequest(new { message = "Không thể vô hiệu hóa tài khoản này" });

            return Ok(new { message = "Đã vô hiệu hóa tài khoản" });
        }

        [HttpPut("users/{id}/activate")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var success = await _authService.ActivateUserAsync(id);
            if (!success)
                return NotFound(new { message = "Không tìm thấy tài khoản" });

            return Ok(new { message = "Đã kích hoạt tài khoản" });
        }

        [HttpPost("users/{id}/reset-password")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ResetPasswordAdmin(int id, [FromBody] ResetPasswordAdminDto dto)
        {
            var success = await _authService.AdminResetPasswordAsync(id, dto.NewPassword);
            if (!success)
                return BadRequest(new { message = "Không thể reset mật khẩu" });

            return Ok(new { message = "Đã reset mật khẩu thành công" });
        }
    }
}