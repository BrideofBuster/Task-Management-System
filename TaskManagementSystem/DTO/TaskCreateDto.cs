using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTO
{
    public class TaskCreateDto
    {
      
            [Required]
            [StringLength(100)]
            public string Title { get; set; }

            [StringLength(500)]
            public string Description { get; set; }

            [Required]
            [RegularExpression("TODO|IN_PROGRESS|DONE")]
            public string Status { get; set; }

            [RegularExpression("LOW|MEDIUM|HIGH")]
            public string Priority { get; set; } = "MEDIUM";

            [Required]
            public int AssigneeId { get; set; }
        
    }
}
