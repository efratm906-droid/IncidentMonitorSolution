
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    // ערוץ שבאמצעותו נשלחות התראות למהנדסים
    public class NotificationChannel
    {
        public int Id { get; set; } // מפתח ראשי

        [Required] // חובה להזין שם לערוץ ההתראות
        [MaxLength(50)] // עד 50 תווים
        public string Name { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } // האם ערוץ ההתראות פעיל

        // רשימת המהנדסים שמשתמשים בערוץ ההתראות
        public ICollection<Engineer> Engineers { get; set; } = new List<Engineer>();
    }
}
