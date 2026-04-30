using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManagerApp.Models;
namespace TaskManagerApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> TaskItems { get; set; }

        public DbSet<Project> Projects { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // CRUCIAL: You must call the base method first, or Identity will break!
            base.OnModelCreating(builder);

            // Turn off cascade delete for the TaskOwner relationship
            builder.Entity<TaskItem>()
                .HasOne(t => t.TaskUser)
                .WithMany()
                .HasForeignKey(t => t.TaskOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Turn off cascade delete for the AssignedUser relationship
            builder.Entity<TaskItem>()
                .HasOne(t => t.AssignedUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);
            // Turn off cascade delete for the AssignedUser relationship
            builder.Entity<Project>()
                .HasOne(t => t.Owner)
                .WithMany()
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
