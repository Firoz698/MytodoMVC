using MytodoMVC.Models;
using MytodoMVC.Models.DTO;

namespace MytodoMVC.Service.Interface
{
    public interface IUserApiService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
        Task<string?> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);

        // 🔹 Profile & Settings related
        Task<UserProfileDto?> GetCurrentUserAsync(string token);
        Task<bool> UpdateProfileAsync(UpdateProfileDto dto, string token);
        Task<bool> ChangePasswordAsync(ChangePasswordDto dto, string token);
    }
}
