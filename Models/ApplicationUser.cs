using Microsoft.AspNetCore.Identity;
namespace TaskManagerApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string FirstName { get; set; } = string.Empty;
        [PersonalData]
        public string LastName { get; set; } = string.Empty;
        //get the user name
        public string GetFullName => $"{FirstName} {LastName}";
        //projects
        public ICollection<Project> Projects { get; set; } = [];
    }
}
