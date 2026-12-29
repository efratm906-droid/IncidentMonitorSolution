using System.ComponentModel.DataAnnotations;

namespace DTO
{
    // אובייקט להעברת נתוני מהנדס בין השרת ללקוח
    public class EngineerDTO
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public bool IsOnCall { get; set; }

        // שם ששונה: ב-Entities השדה נקרא SlackHandle
        public string? SlackName { get; set; }

        public int? PreferredChannelId { get; set; }

        // שדה נוסף לתצוגה: שם ערוץ ההתראות
        public string? PreferredChannelName { get; set; }

        // שדה מחושב: שם פרטי + שם משפחה
        public string? FullName { get; set; }
    }
}