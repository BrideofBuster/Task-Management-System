using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var fixedDate = new DateTime(2025, 08, 02, 12, 0, 0, DateTimeKind.Utc);

            //Had to prepare a short C# console script that generates BCrypt hashes mainly because data seeding must generate constant values
            string adminHash = BCrypt.Net.BCrypt.HashPassword("admin123");
            string userHash = BCrypt.Net.BCrypt.HashPassword("user123");


            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Email = "admin@example.com", Password = adminHash, Role = "ADMIN", CreatedAt = fixedDate },
                new User { Id = 2, Username = "user", Email = "user@example.com", Password = userHash, Role = "USER", CreatedAt = fixedDate }
            );

            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Setup project", Description = "Initialize backend and frontend", Status = "DONE", Priority = "HIGH", AssigneeId = 1, CreatorId = 1, CreatedAt = fixedDate, UpdatedAt = fixedDate },
                new TaskItem { Id = 2, Title = "Design UI", Description = "Create dashboard layout", Status = "IN_PROGRESS", Priority = "MEDIUM", AssigneeId = 2, CreatorId = 1, CreatedAt = fixedDate, UpdatedAt = fixedDate },
                new TaskItem { Id = 3, Title = "Implement authentication", Description = "Setup JWT authentication", Status = "TODO", Priority = "HIGH", AssigneeId = 1, CreatorId = 1, CreatedAt = fixedDate, UpdatedAt = fixedDate }
            );
        }
    }
}
