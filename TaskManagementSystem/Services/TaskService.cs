using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTO;
using TaskManagementSystem.Interface;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetTasks(string status, int? assigneeId)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (assigneeId.HasValue)
                query = query.Where(t => t.AssigneeId == assigneeId.Value);

            return await query.ToListAsync();
        }

        public async Task<TaskItem> CreateTask(TaskCreateDto taskDto, int creatorId)
        {
            var task = new TaskItem
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                Status = taskDto.Status,
                Priority = taskDto.Priority,
                AssigneeId = taskDto.AssigneeId,
                CreatorId = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                throw new KeyNotFoundException("Task not found");
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateTask(int id, TaskUpdateDto taskDto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                throw new KeyNotFoundException("Task not found");
            task.Title = taskDto.Title ?? task.Title;
            task.Description = taskDto.Description ?? task.Description;
            task.Status = taskDto.Status ?? task.Status;
            task.Priority = taskDto.Priority ?? task.Priority;
            task.AssigneeId = taskDto.AssigneeId;
            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }


}
