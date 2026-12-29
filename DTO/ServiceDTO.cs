using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני שירות בין השרת ללקוח
    public class ServiceDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        // שם ששונה: ב-Entities השדה נקרא Description
        [Required]
        public string Details { get; set; } = string.Empty;

        [Required]
        public string Environment { get; set; } = string.Empty;

        // שדה מחושב: כמה תקלות שעדיין לא נפתרו יש לשירות
        public int ActiveIncidentsCount { get; set; }
    }
}