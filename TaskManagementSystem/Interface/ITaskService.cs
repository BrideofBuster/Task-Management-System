using TaskManagementSystem.DTO;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Interface
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetTasks(string status, int? assigneeId);
        Task<TaskItem> CreateTask(TaskCreateDto taskDto, int creatorId);
        Task UpdateTask(int id, TaskUpdateDto taskDto);
        Task DeleteTask(int id);


    }
}
