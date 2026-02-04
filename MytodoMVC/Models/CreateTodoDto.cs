namespace MytodoMVC.Models
{
    public class CreateTodoDto
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // StatusId refers to your Todo Status (e.g., Pending = 1, Completed = 2)
        public int StatusId { get; set; } = 1;
    }
}
