using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyKho.Controllers;
using QuanLyKho.Data;
using QuanLyKho.DTOs.Auth;
using QuanLyKho.Entities;
using QuanLyKho.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyKho.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly JwtTokenService _jwtTokenService;
        private readonly WarehouseDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            JwtTokenService jwtTokenService,
            WarehouseDbContext context,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static string ComputeSha256Hash(string rawData)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToBase64String(bytes);
        }

        private async Task LogLoginAsync(
            int? userId, string username, bool success,
            string? failureReason, string ipAddress, string userAgent)
        {
            // ✅ BUG #5 FIX: Log ngay cả khi userId null (username không tồn tại)
            _context.LoginLogs.Add(new LoginLog
            {
                UserId = userId,
                Username = username,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Success = success,
                FailureReason = failureReason
            });
            await _context.SaveChangesAsync();
        }

        private async Task SaveRefreshTokenAsync(int userId, string refreshToken, string ipAddress)
        {
            var tokenHash = ComputeSha256Hash(refreshToken);
            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = userId,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedByIp = ipAddress,
                Revoked = false
            });
            await _context.SaveChangesAsync();
        }

        private async Task RevokeAllTokensAsync(int userId, string reason = "revoked")
        {
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && !rt.Revoked)
                .ToListAsync();

            foreach (var t in tokens)
            {
                t.Revoked = true;
                t.RevokedAt = DateTime.UtcNow;
                t.RevokedByIp = reason;
            }
            await _context.SaveChangesAsync();
        }

        private async Task<AuthResult> BuildTokenResult(User user, string ipAddress)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            await SaveRefreshTokenAsync(user.Id, refreshToken, ipAddress);

            return new AuthResult
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = MapUserDto(user, roles)
            };
        }

        private static UserDto MapUserDto(User user, IList<string> roles) => new()
        {
            Id = user.Id,
            Username = user.UserName,
            FullName = user.FullName,
            Email = user.Email,
            Roles = roles.ToList(),
            WarehouseId = user.WarehouseId,
            IsActive = user.IsActive
        };

        private async Task EnsureRoleExistsAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new Role { Name = roleName });
        }

        // ── UC: Đăng ký (public) ─────────────────────────────────────────────

        public async Task<AuthResult> RegisterAsync(RegisterDto dto, string ipAddress)
        {
            var allowedRoles = new[] { "Nhân viên kho", "Kế toán/Mua hàng" };
            if (!allowedRoles.Contains(dto.Role))
                return new AuthResult
                {
                    Success = false,
                    Message = $"Tự đăng ký chỉ được chọn: {string.Join(", ", allowedRoles)}"
                };

            if (await _userManager.FindByNameAsync(dto.Username) != null)
                return new AuthResult { Success = false, Message = "Username đã tồn tại" };

            if (!string.IsNullOrEmpty(dto.Email) && await _userManager.FindByEmailAsync(dto.Email) != null)
                return new AuthResult { Success = false, Message = "Email đã tồn tại" };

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
                return new AuthResult
                {
                    Success = false,
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };

            await EnsureRoleExistsAsync(dto.Role);
            await _userManager.AddToRoleAsync(user, dto.Role);

            _logger.LogInformation("[AUDIT] Self-register: user={User} role={Role} ip={Ip}",
                user.UserName, dto.Role, ipAddress);

            return await BuildTokenResult(user, ipAddress);
        }

        // ── UC: Admin tạo tài khoản ──────────────────────────────────────────

        public async Task<AuthResult> RegisterByAdminAsync(RegisterDto dto, int adminId)
        {
            // ✅ BUG #3 FIX: Kiểm tra role hợp lệ
            if (!AuthController.SystemRoles.Contains(dto.Role))
                return new AuthResult { Success = false, Message = "Role không hợp lệ" };

            if (await _userManager.FindByNameAsync(dto.Username) != null)
                return new AuthResult { Success = false, Message = "Username đã tồn tại" };

            if (!string.IsNullOrEmpty(dto.Email) && await _userManager.FindByEmailAsync(dto.Email) != null)
                return new AuthResult { Success = false, Message = "Email đã tồn tại" };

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
                return new AuthResult
                {
                    Success = false,
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };

            await EnsureRoleExistsAsync(dto.Role);
            await _userManager.AddToRoleAsync(user, dto.Role);

            // ✅ BUG #4 FIX: Audit log đầy đủ
            _logger.LogWarning(
                "[AUDIT] Admin {AdminId} tạo tài khoản: user={User} role={Role}",
                adminId, user.UserName, dto.Role);

            return await BuildTokenResult(user, "admin-create");
        }

        // ── UC: Đăng nhập ────────────────────────────────────────────────────

        public async Task<AuthResult> LoginAsync(LoginDto dto, string ipAddress, string userAgent)
        {
            // ✅ BUG #5 FIX: Tách biệt check user==null vs !IsActive nhưng
            // trả về cùng message để không leak thông tin
            var user = await _userManager.FindByNameAsync(dto.Username);

            if (user == null)
            {
                await LogLoginAsync(null, dto.Username, false,
                    "user_not_found", ipAddress, userAgent);
                return new AuthResult { Success = false, Message = "Thông tin đăng nhập không hợp lệ" };
            }

            if (!user.IsActive)
            {
                await LogLoginAsync(user.Id, dto.Username, false,
                    "account_inactive", ipAddress, userAgent);
                return new AuthResult { Success = false, Message = "Thông tin đăng nhập không hợp lệ" };
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await LogLoginAsync(user.Id, dto.Username, false,
                    "account_locked", ipAddress, userAgent);
                return new AuthResult
                {
                    Success = false,
                    Message = "Tài khoản tạm thời bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau 15 phút."
                };
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
            {
                await _userManager.AccessFailedAsync(user);
                await LogLoginAsync(user.Id, dto.Username, false,
                    "invalid_password", ipAddress, userAgent);
                return new AuthResult { Success = false, Message = "Thông tin đăng nhập không hợp lệ" };
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            await LogLoginAsync(user.Id, dto.Username, true, null, ipAddress, userAgent);

            return await BuildTokenResult(user, ipAddress);
        }

        // ── UC: Refresh Token ─────────────────────────────────────────────────

        public async Task<AuthResult> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            var tokenHash = ComputeSha256Hash(refreshToken);
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash && !rt.Revoked);

            if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
                return new AuthResult
                {
                    Success = false,
                    Message = "Refresh token không hợp lệ hoặc đã hết hạn"
                };

            var user = storedToken.User;
            if (user == null || !user.IsActive)
                return new AuthResult { Success = false, Message = "Người dùng không hợp lệ" };

            // ✅ Token rotation: revoke cũ, cấp mới
            storedToken.Revoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.RevokedByIp = ipAddress;
            await _context.SaveChangesAsync();

            return await BuildTokenResult(user, ipAddress);
        }

        // ── UC: Đăng xuất ────────────────────────────────────────────────────

        public async Task<bool> LogoutAsync(int userId, string refreshToken)
        {
            // ✅ BUG #1 (Logic): Revoke đúng token theo hash
            var tokenHash = ComputeSha256Hash(refreshToken);
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt =>
                    rt.TokenHash == tokenHash && rt.UserId == userId && !rt.Revoked);

            if (storedToken != null)
            {
                storedToken.Revoked = true;
                storedToken.RevokedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("[AUDIT] Logout: userId={UserId}", userId);
            return true;
        }

        // ── UC: Đổi mật khẩu ─────────────────────────────────────────────────

        public async Task<AuthResult> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return new AuthResult { Success = false, Message = "Không tìm thấy người dùng" };

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return new AuthResult
                {
                    Success = false,
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };

            // Thu hồi toàn bộ refresh token cũ (đặc tả 9.9)
            await RevokeAllTokensAsync(userId, "password_changed");
            _logger.LogInformation("[AUDIT] ChangePassword: userId={UserId}", userId);

            return await BuildTokenResult(user, "change-password");
        }

        // ── UC: Quên mật khẩu ────────────────────────────────────────────────

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive)
                return false; // Không báo lý do để tránh leak thông tin

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // ✅ BUG #2 FIX: KHÔNG log token ra console/file — chỉ gửi email
            // TODO: Thay bằng EmailService thực tế (SendGrid/MailKit)
            // await _emailService.SendResetPasswordAsync(user.Email!, token);
            _logger.LogInformation(
                "[AUDIT] ForgotPassword requested for userId={UserId} — reset token generated",
                user.Id);

            return true;
        }

        // ── UC: Reset mật khẩu ───────────────────────────────────────────────

        public async Task<AuthResult> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive)
                return new AuthResult { Success = false, Message = "Thông tin không hợp lệ" };

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
                return new AuthResult
                {
                    Success = false,
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };

            await RevokeAllTokensAsync(user.Id, "password_reset");
            _logger.LogInformation("[AUDIT] PasswordReset: userId={UserId}", user.Id);

            return new AuthResult { Success = true, Message = "Mật khẩu đã được thay đổi" };
        }

        // ── UC: Quản lý User ─────────────────────────────────────────────────

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var result = new List<UserDto>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                result.Add(MapUserDto(u, roles));
            }
            return result;
        }

        public async Task<UserDto> GetCurrentUserAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return null!;
            var roles = await _userManager.GetRolesAsync(user);
            return MapUserDto(user, roles);
        }

        public async Task<bool> DeactivateUserAsync(int userId, int currentUserId)
        {
            if (userId == currentUserId) return false;

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            user.IsActive = false;
            await _userManager.UpdateAsync(user);
            await RevokeAllTokensAsync(userId, "admin_deactivate");

            _logger.LogWarning(
                "[AUDIT] DeactivateUser: userId={UserId} by adminId={AdminId}",
                userId, currentUserId);
            return true;
        }

        public async Task<bool> ActivateUserAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            user.IsActive = true;
            await _userManager.UpdateAsync(user);
            _logger.LogInformation("[AUDIT] ActivateUser: userId={UserId}", userId);
            return true;
        }

        public async Task<bool> AdminResetPasswordAsync(int userId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
            if (!result.Succeeded) return false;

            await RevokeAllTokensAsync(userId, "admin_reset_password");
            _logger.LogWarning("[AUDIT] AdminResetPassword: userId={UserId}", userId);
            return true;
        }
    }
}