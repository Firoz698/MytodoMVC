using System;
using System.ComponentModel.DataAnnotations;

namespace MytodoMVC.Models
{
    public class UpdateTodoDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        // Optional due date
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        // Task completion status
        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; } = false;

        // Optional status id (Pending = 1, Completed = 2)
        public int? StatusId { get; set; }
    }
}
