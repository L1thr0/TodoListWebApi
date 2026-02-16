using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace ToDoList.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
                
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<User> Users { get;set; }
        public DbSet<TodoList> TodoLists { get; set; }
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<ProjectUser> ProjectUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectUser>()
                .HasKey(pu => new { pu.ProjectId, pu.UserId });
            modelBuilder.Entity<ProjectUser>()
                .HasOne(p => p.Project)
                .WithMany(pu => pu.ProjectUsers)
                .HasForeignKey(p => p.ProjectId);
            modelBuilder.Entity<ProjectUser>()
                .HasOne(u => u.User)
                .WithMany(pu => pu.ProjectUsers)
                .HasForeignKey(u => u.UserId);
        }
    }
}
