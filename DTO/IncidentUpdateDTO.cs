using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני עדכון תקלה בין השרת ללקוח
    public class IncidentUpdateDTO
    {
        public int Id { get; set; }

        // שם ששונה: ב-Entities השדה נקרא Message
        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int IncidentId { get; set; }

        public int EngineerId { get; set; }

        // שדות נוספים לתצוגה
        public string? IncidentTitle { get; set; }

        public string? EngineerName { get; set; }

        // שדה מחושב: לפני כמה ימים נכתב העדכון
        public int DaysAgo { get; set; }
    }
}