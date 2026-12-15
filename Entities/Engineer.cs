
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    // מהנדס שאחראי לטיפול בתקלות
    public class Engineer
    {
        public int Id { get; set; } // מזהה ייחודי

        public string FirstName { get; set; } = string.Empty; // שם פרטי
        public string LastName { get; set; } = string.Empty; // שם משפחה

        [Required] // כתובת המייל היא שדה חובה
        [MaxLength(150)] // עד 150 תווים
        public string Email { get; set; } = string.Empty;

        public bool IsOnCall { get; set; } // האם המהנדס נמצא בכוננות

        public string? SlackHandle { get; set; } // מזהה אופציונלי ב-Slack

        public int? PreferredChannelId { get; set; } // מפתח זר לערוץ ההתראות המועדף

        public NotificationChannel? PreferredChannel { get; set; } // ערוץ ההתראות המועדף
    }
}
