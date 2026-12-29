using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני תקלה בין השרת ללקוח
    public class IncidentDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 3)]
        public int Severity { get; set; }

        public string Status { get; set; } = "Open";

        public DateTime OpenedAt { get; set; }

        // שם ששונה: ב-Entities השדה נקרא ResolvedAt
        public DateTime? ClosedAt { get; set; }

        public int ServiceId { get; set; }

        public int AssignedEngineerId { get; set; }

        // שדות נוספים לתצוגה, במקום להחזיר אובייקטים שלמים
        public string? ServiceName { get; set; }

        public string? EngineerName { get; set; }

        // שדה מחושב: כמה ימים התקלה פתוחה (או הייתה פתוחה עד שנסגרה)
        public int DaysOpen { get; set; }
    }
}