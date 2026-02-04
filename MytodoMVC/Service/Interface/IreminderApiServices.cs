using MytodoMVC.Models;

namespace MytodoMVC.Service.Interface
{
    public interface IreminderApiServices
    {
        Task<ReminderResponseDto?> CreateReminderAsync(int todoId, DateTime reminderTime);
        Task<List<ReminderResponseDto>> GetPendingRemindersAsync();
        Task<bool> MarkReminderSentAsync(int reminderId);
    }
}
