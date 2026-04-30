using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApp.Models
{
    public class Project
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        //project owner
        [Required]
        public string OwnerId { get; set; } = string.Empty;
        
        [ForeignKey("OwnerId")]
        public ApplicationUser? Owner { get; set; }
        //users on the project
        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
        //tasks for the project
        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();

    }
}
