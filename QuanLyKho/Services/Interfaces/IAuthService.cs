using QuanLyKho.DTOs.Auth;

namespace QuanLyKho.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterDto dto, string ipAddress);
        Task<AuthResult> LoginAsync(LoginDto dto, string ipAddress, string userAgent);
        Task<AuthResult> RefreshTokenAsync(string refreshToken, string ipAddress);
        Task<bool> LogoutAsync(int userId, string refreshToken);
        Task<AuthResult> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<AuthResult> ResetPasswordAsync(ResetPasswordDto dto);
        Task<AuthResult> RegisterByAdminAsync(RegisterDto dto, int adminId);
        Task<IEnumerable<UserDto>> GetUsersAsync();
        Task<bool> DeactivateUserAsync(int userId, int currentUserId);
        Task<bool> ActivateUserAsync(int userId);
        Task<bool> AdminResetPasswordAsync(int userId, string newPassword);
        Task<UserDto> GetCurrentUserAsync(int userId);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public UserDto? User { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
    }
}