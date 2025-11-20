using Microsoft.EntityFrameworkCore;
using Task.Models;

namespace Task.Data
{
    public class TaskContext:DbContext
    {
        public TaskContext(DbContextOptions<TaskContext> options):base(options)
        {
        }
        public DbSet<Models.TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //global query filter to exclude soft-deleted entities
            modelBuilder.Entity<TaskItem>().HasQueryFilter(t => !t.IsDeleted);
            //default value for CreatedAt column
            modelBuilder.Entity<Models.TaskItem>()
                .Property(t => t.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            base.OnModelCreating(modelBuilder);
        }
    }
}
