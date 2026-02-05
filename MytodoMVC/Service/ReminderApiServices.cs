using MytodoMVC.Models;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MytodoMVC.Service
{
    public class ReminderApiService : IreminderApiServices
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReminderApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void SetAuthorizationHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWT");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<ReminderResponseDto?> CreateReminderAsync(int todoId, DateTime reminderTime)
        {
            try
            {
                SetAuthorizationHeader();

                var dto = new { TodoId = todoId, ReminderTime = reminderTime };
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Reminder", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<ReminderResponseDto>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<ReminderResponseDto>> GetPendingRemindersAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("Reminder/pending");

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var reminders = JsonSerializer.Deserialize<List<ReminderResponseDto>>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return reminders ?? new List<ReminderResponseDto>();
                }

                return new List<ReminderResponseDto>();
            }
            catch (Exception)
            {
                return new List<ReminderResponseDto>();
            }
        }

        public async Task<bool> MarkReminderSentAsync(int reminderId)
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.PutAsync($"Reminder/{reminderId}/mark-sent", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}