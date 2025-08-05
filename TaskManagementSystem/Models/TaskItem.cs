namespace TaskManagementSystem.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "TODO"; // TODO, IN_PROGRESS, DONE
        public string Priority { get; set; } = "MEDIUM"; // LOW, MEDIUM, HIGH

        public int AssigneeId { get; set; }
       
        public int CreatorId { get; set; } // ID of the user who created the task

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
 
        

    }
}
