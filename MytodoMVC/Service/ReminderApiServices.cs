using MytodoMVC.Models;
using MytodoMVC.Models.DTO;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MytodoMVC.Service
{
    public class ReminderApiServices : IUserApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContext;

        public ReminderApiServices(HttpClient httpClient, IHttpContextAccessor httpContext)
        {
            _httpClient = httpClient;
            _httpContext = httpContext;
        }

        private void AddJwtToken()
        {
            var token = _httpContext.HttpContext.Session.GetString("JWT");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // Create Reminder
        public async Task<ReminderResponseDto?> CreateReminderAsync(int todoId, DateTime reminderTime)
        {
            AddJwtToken();

            var response = await _httpClient.PostAsync(
                $"reminder?todoId={todoId}&reminderTime={reminderTime:o}",
                null
            );

            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ReminderResponseDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        // Get Pending Reminders
        public async Task<List<ReminderResponseDto>> GetPendingRemindersAsync()
        {
            AddJwtToken();

            var response = await _httpClient.GetAsync("reminder/pending");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ReminderResponseDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ReminderResponseDto>();
        }

        // Mark Reminder as Sent
        public async Task<bool> MarkReminderSentAsync(int reminderId)
        {
            AddJwtToken();

            var response = await _httpClient.PostAsync($"reminder/{reminderId}/mark-sent", null);
            return response.IsSuccessStatusCode;
        }

        public Task<bool> RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<string?> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
