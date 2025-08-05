using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTO;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
   
        [Authorize]
        [ApiController]
        [Route("api/tasks")]
        public class TasksController : ControllerBase
        {
            private readonly AppDbContext _context;

            public TasksController(AppDbContext context)
            {
                _context = context;
            }

            //[HttpGet]
            //public async Task<IActionResult> GetTasks([FromQuery] string status, [FromQuery] int? assignee)
            //{
            //    var query = _context.Tasks.AsQueryable();

            //    if (!string.IsNullOrEmpty(status))
            //        query = query.Where(t => t.Status == "status");

            //    if (assignee.HasValue)
            //        query = query.Where(t => t.AssigneeId == assignee.Value);

            //    return Ok(await query.ToListAsync());
            //}
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return Ok(tasks);
        }

        [HttpPost]
            public async Task<IActionResult> CreateTask(TaskCreateDto taskDto)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                var task = new TaskItem
                {
                    Title = taskDto.Title,
                    Description = taskDto.Description,
                    Status = taskDto.Status,
                    Priority = taskDto.Priority,
                    AssigneeId = taskDto.AssigneeId,
                    CreatorId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateTask(int id, TaskUpdateDto taskDto)
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null) return NotFound();

                task.Title = taskDto.Title ?? task.Title;
                task.Description = taskDto.Description ?? task.Description;
                task.Status = taskDto.Status ?? task.Status;
                task.Priority = taskDto.Priority ?? task.Priority;
                task.AssigneeId = taskDto.AssigneeId;
                task.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteTask(int id)
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null) return NotFound();

                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }


    
}
