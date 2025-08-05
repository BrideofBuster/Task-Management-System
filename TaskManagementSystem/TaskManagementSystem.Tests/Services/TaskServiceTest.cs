using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTO;
using TaskManagementSystem.Interface;
using TaskManagementSystem.Models;
using TaskManagementSystem.Services;
using Xunit;

namespace TaskManagementSystem.Tests.Services
{
    public class TaskServiceTests : IDisposable
    {
        private readonly AppDbContext _context;
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskServiceTestDb")
                .Options;

            _context = new AppDbContext(options);
            SeedTestData();

            _service = new TaskService(_context);
        }

        private void SeedTestData()
        {
            // Add users
            var users = new List<User>
            {
                new User { Id = 1, Username = "admin", Email = "admin@example.com", Password = "hash1", Role = "ADMIN" },
                new User { Id = 2, Username = "user1", Email = "user1@example.com", Password = "hash2", Role = "USER" },
                new User { Id = 3, Username = "user2", Email = "user2@example.com", Password = "hash3", Role = "USER" }
            };

            // Add tasks
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Task 1", Status = "TODO", AssigneeId = 2, CreatorId = 1, CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new TaskItem { Id = 2, Title = "Task 2", Status = "IN_PROGRESS", AssigneeId = 3, CreatorId = 1, CreatedAt = DateTime.UtcNow.AddDays(-1) },
                new TaskItem { Id = 3, Title = "Task 3", Status = "DONE", AssigneeId = 2, CreatorId = 1, CreatedAt = DateTime.UtcNow },
                new TaskItem { Id = 4, Title = "Task 4", Status = "TODO", AssigneeId = 3, CreatorId = 2, CreatedAt = DateTime.UtcNow }
            };

            _context.Users.AddRange(users);
            _context.Tasks.AddRange(tasks);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetTasks_NoFilters_ReturnsAllTasks()
        {
            // Act
            var tasks = await _service.GetTasks(null, null);

            // Assert
            Assert.Equal(4, tasks.Count());
        }

        [Fact]
        public async Task GetTasks_FilterByStatus_ReturnsFilteredTasks()
        {
            // Act
            var tasks = await _service.GetTasks("TODO", null);

            // Assert
            Assert.Equal(2, tasks.Count());
            Assert.All(tasks, t => Assert.Equal("TODO", t.Status));
        }

        [Fact]
        public async Task GetTasks_FilterByAssignee_ReturnsFilteredTasks()
        {
            // Act
            var tasks = await _service.GetTasks(null, 2);

            // Assert
            Assert.Equal(2, tasks.Count());
            Assert.All(tasks, t => Assert.Equal(2, t.AssigneeId));
        }

        [Fact]
        public async Task GetTasks_FilterByStatusAndAssignee_ReturnsFilteredTasks()
        {
            // Act
            var tasks = await _service.GetTasks("TODO", 3);

            // Assert
            Assert.Single(tasks);
            Assert.Equal("TODO", tasks.First().Status);
            Assert.Equal(3, tasks.First().AssigneeId);
        }

        [Fact]
        public async Task CreateTask_ValidData_CreatesTask()
        {
            // Arrange
            var taskDto = new TaskCreateDto
            {
                Title = "New Task",
                Description = "Test description",
                Status = "IN_PROGRESS",
                Priority = "HIGH",
                AssigneeId = 2
            };
            int creatorId = 1;

            // Act
            var task = await _service.CreateTask(taskDto, creatorId);

            // Assert
            Assert.NotNull(task);
            Assert.Equal("New Task", task.Title);
            Assert.Equal(creatorId, task.CreatorId);

            // Verify database
            var dbTask = await _context.Tasks.FindAsync(task.Id);
            Assert.NotNull(dbTask);
        }

        [Fact]
        public async Task CreateTask_InvalidAssignee_ThrowsException()
        {
            // Arrange
            var taskDto = new TaskCreateDto
            {
                Title = "Invalid Task",
                AssigneeId = 99 // Invalid user ID
            };
            int creatorId = 1;

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.CreateTask(taskDto, creatorId));
        }

        [Fact]
        public async Task UpdateTask_ValidId_UpdatesTask()
        {
            // Arrange
            int taskId = 1;
            var updateDto = new TaskUpdateDto
            {
                Title = "Updated Title",
                Description = "Updated description",
                Status = "DONE",
                Priority = "LOW",
                AssigneeId = 3
            };

            // Act
            await _service.UpdateTask(taskId, updateDto);

            // Assert
            var updatedTask = await _context.Tasks.FindAsync(taskId);
            Assert.NotNull(updatedTask);
            Assert.Equal("Updated Title", updatedTask.Title);
            Assert.Equal("Updated description", updatedTask.Description);
            Assert.Equal("DONE", updatedTask.Status);
            Assert.Equal("LOW", updatedTask.Priority);
            Assert.Equal(3, updatedTask.AssigneeId);
            Assert.True(updatedTask.UpdatedAt > updatedTask.CreatedAt);
        }

        [Fact]
        public async Task UpdateTask_InvalidId_ThrowsKeyNotFoundException()
        {
            // Arrange
            int invalidId = 99;
            var updateDto = new TaskUpdateDto { Title = "Updated" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.UpdateTask(invalidId, updateDto));
        }

        [Fact]
        public async Task UpdateTask_InvalidAssignee_ThrowsException()
        {
            // Arrange
            int taskId = 1;
            var updateDto = new TaskUpdateDto
            {
                AssigneeId = 99 // Invalid user ID
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateTask(taskId, updateDto));
        }

        [Fact]
        public async Task DeleteTask_ValidId_DeletesTask()
        {
            // Arrange
            int taskId = 1;

            // Act
            await _service.DeleteTask(taskId);

            // Assert
            var deletedTask = await _context.Tasks.FindAsync(taskId);
            Assert.Null(deletedTask);
        }

        [Fact]
        public async Task DeleteTask_InvalidId_ThrowsKeyNotFoundException()
        {
            // Arrange
            int invalidId = 99;

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.DeleteTask(invalidId));
        }

        [Fact]
        public async Task UpdateTaskStatus_ValidTransition_UpdatesStatus()
        {
            // Arrange
            int taskId = 1; // Current status: TODO
            var updateDto = new TaskUpdateDto { Status = "IN_PROGRESS" };

            // Act
            await _service.UpdateTask(taskId, updateDto);

            // Assert
            var updatedTask = await _context.Tasks.FindAsync(taskId);
            Assert.Equal("IN_PROGRESS", updatedTask.Status);
        }

        [Fact]
        public async Task UpdateTaskStatus_InvalidTransition_ThrowsException()
        {
            // Arrange
            int taskId = 3; // Current status: DONE
            var updateDto = new TaskUpdateDto { Status = "TODO" }; // Invalid transition

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateTask(taskId, updateDto));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}