using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני ערוץ התראות בין השרת ללקוח
    public class NotificationChannelDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // שם ששונה: ב-Entities השדה נקרא IsEnabled
        public bool IsActive { get; set; }

        // שדה מחושב: כמה מהנדסים משתמשים בערוץ
        public int EngineersCount { get; set; }
    }
}