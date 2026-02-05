using MytodoMVC.Models;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MytodoMVC.Service
{
    public class TodoApiService : ItodoApiServices
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TodoApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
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

        public async Task<TodoResponseDto?> CreateTodoAsync(CreateTodoDto dto)
        {
            try
            {
                SetAuthorizationHeader();
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Todo", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TodoResponseDto>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<TodoResponseDto>> GetTodosAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("Todo");

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var todos = JsonSerializer.Deserialize<List<TodoResponseDto>>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return todos ?? new List<TodoResponseDto>();
                }

                return new List<TodoResponseDto>();
            }
            catch (Exception)
            {
                return new List<TodoResponseDto>();
            }
        }

        public async Task<TodoResponseDto?> GetTodoByIdAsync(int id)
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync($"Todo/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TodoResponseDto>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> UpdateTodoAsync(int id, UpdateTodoDto dto)
        {
            try
            {
                SetAuthorizationHeader();
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"Todo/{id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.DeleteAsync($"Todo/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}