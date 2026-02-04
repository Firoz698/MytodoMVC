namespace MytodoMVC.Models
{
    public class ReminderResponseDto
    {
        public int Id { get; set; }
        public int TodoId { get; set; }
        public string TodoTitle { get; set; } = "";
        public int UserId { get; set; }
        public DateTime ReminderTime { get; set; }
        public bool IsSent { get; set; }
    }
}
