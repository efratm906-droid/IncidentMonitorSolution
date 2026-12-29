using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני בדיקת תקינות בין השרת ללקוח
    public class HealthCheckDTO
    {
        public int Id { get; set; }

        public DateTime CheckedAt { get; set; }

        // שם ששונה: ב-Entities השדה נקרא ResponseTimeMs
        [Range(0, int.MaxValue)]
        public int DurationMs { get; set; }

        [Range(0, 599)]
        public int StatusCode { get; set; }

        public bool IsSuccess { get; set; }

        public int EndpointId { get; set; }

        // שדה נוסף לתצוגה: נקודת הקצה שנבדקה
        public string? EndpointName { get; set; }

        // שדה מחושב: Fast / Medium / Slow לפי זמן התגובה
        public string? SpeedLevel { get; set; }
    }
}