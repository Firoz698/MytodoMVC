using MytodoMVC.Models;
using MytodoMVC.Service.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MytodoMVC.Service
{
    public class TodoAPiServices : ItodoApiServices
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContext;

        public TodoAPiServices(HttpClient httpClient, IHttpContextAccessor httpContext)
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

        // Create Todo
        public async Task<TodoResponseDto?> CreateTodoAsync(CreateTodoDto dto)
        {
            AddJwtToken();

            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("todo", content);

            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TodoResponseDto>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Get All Todos
        public async Task<List<TodoResponseDto>> GetTodosAsync()
        {
            AddJwtToken();

            var response = await _httpClient.GetAsync("todo");
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TodoResponseDto>>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<TodoResponseDto>();
        }

        // Get Todo by Id
        public async Task<TodoResponseDto?> GetTodoByIdAsync(int id)
        {
            AddJwtToken();

            var response = await _httpClient.GetAsync($"todo/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TodoResponseDto>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Update Todo
        public async Task<bool> UpdateTodoAsync(int id, UpdateTodoDto dto)
        {
            AddJwtToken();

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"todo/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Delete Todo
        public async Task<bool> DeleteTodoAsync(int id)
        {
            AddJwtToken();
            var response = await _httpClient.DeleteAsync($"todo/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
