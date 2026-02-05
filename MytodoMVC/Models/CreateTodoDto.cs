using System;
using System.ComponentModel.DataAnnotations;

namespace MytodoMVC.Models
{
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        // Optional due date for the task
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        // Default status: Pending = 1
        public int StatusId { get; set; } = 1;
    }
}
