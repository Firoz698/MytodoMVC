using MytodoMVC.Models;
using MytodoMVC.Models.DTO;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MytodoMVC.Service
{
    public class UserApiService : IUserApiService
    {
        private readonly HttpClient _httpClient;

        public UserApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // REGISTER
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("auth/register", content);
            return response.IsSuccessStatusCode;
        }

        // LOGIN
        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("auth/login", content);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LoginResponseDto>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // FORGOT PASSWORD
        public async Task<string?> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("auth/forgot-password", content);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            return result.GetProperty("resetToken").GetString();
        }

        // RESET PASSWORD
        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("auth/reset-password", content);
            return response.IsSuccessStatusCode;
        }
    }
}
