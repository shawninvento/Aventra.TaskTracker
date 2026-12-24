using Microsoft.EntityFrameworkCore;

namespace Aventra.TaskTracker.Data
{
    public class TaskTrackerDb : DbContext
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserPassword> UserPasswords { get; set; }

        public TaskTrackerDb(DbContextOptions<TaskTrackerDb> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskTrackerDb).Assembly);
        }
    }
}
