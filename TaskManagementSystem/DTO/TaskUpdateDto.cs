using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTO
{
    public class TaskUpdateDto
    {
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [RegularExpression("TODO|IN_PROGRESS|DONE")]
        public string Status { get; set; }

        [RegularExpression("LOW|MEDIUM|HIGH")]
        public string Priority { get; set; }

        public int AssigneeId { get; set; }
    }
}
