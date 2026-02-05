namespace MytodoMVC.Models
{
    public class TodoResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public bool IsCompleted { get; set; }   // ✅ FIXED

        public int UserId { get; set; }

        public string UserName { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }   // ✅ ADDED
    }
}
