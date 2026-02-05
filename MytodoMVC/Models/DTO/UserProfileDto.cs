namespace MytodoMVC.Models.DTO
{
    public class UserProfileDto
    {
        public int Id { get; set; }                // User ID
        public string UserName { get; set; } = ""; // Username / Login Name
        public string FullName { get; set; } = ""; // Full name of the user
        public string Email { get; set; } = "";    // Email address
        public string PhoneNumber { get; set; } = ""; // Phone number (optional)
        public string? ProfilePictureUrl { get; set; } // URL of profile picture (optional)
        public DateTime CreatedAt { get; set; }    // Account creation date
    }
}
