
using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class IncidentDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 3)]
        public int Severity { get; set; }

        public string Status { get; set; } = "Open";

        public int ServiceId { get; set; }

        public int AssignedEngineerId { get; set; }
    }
}
