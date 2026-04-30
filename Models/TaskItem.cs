
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        // Task creator
        public string TaskOwnerId { get; set; } = string.Empty;
        [ForeignKey("TaskOwnerId")]
        public ApplicationUser? TaskUser { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }

        // User assigned to task
        [Required]
        public string AssignedUserId { get; set; } = string.Empty;


        public ApplicationUser? AssignedUser { get; set; }

        // Link to project
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

    }
}
