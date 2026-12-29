using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני נקודת קצה בין השרת ללקוח
    public class EndpointDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Path { get; set; } = string.Empty;

        // שם ששונה: ב-Entities השדה נקרא HttpMethod
        [Required]
        [MaxLength(10)]
        public string Method { get; set; } = string.Empty;

        public int ServiceId { get; set; }

        // שדה נוסף לתצוגה: שם השירות
        public string? ServiceName { get; set; }

        // שדה מחושב: סוג הפעולה + הנתיב, למשל POST /login
        public string? DisplayName { get; set; }
    }
}