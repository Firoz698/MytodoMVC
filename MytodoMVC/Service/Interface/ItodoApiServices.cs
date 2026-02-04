using MytodoMVC.Models;

namespace MytodoMVC.Service.Interface
{
    public interface ItodoApiServices
    {
        Task<TodoResponseDto?> CreateTodoAsync(CreateTodoDto dto);
        Task<List<TodoResponseDto>> GetTodosAsync();
        Task<TodoResponseDto?> GetTodoByIdAsync(int id);
        Task<bool> UpdateTodoAsync(int id, UpdateTodoDto dto);
        Task<bool> DeleteTodoAsync(int id);
    }
}
