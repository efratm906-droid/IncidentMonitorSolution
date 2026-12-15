
using System;

namespace Entities
{
    // בדיקת תקינות בודדת על נקודת קצה
    public class HealthCheck
    {
        public int Id { get; set; } // מפתח ראשי

        public DateTime CheckedAt { get; set; } // מועד ביצוע הבדיקה

        public int ResponseTimeMs { get; set; } // זמן תגובה במילישניות

        public int StatusCode { get; set; } // קוד תשובת HTTP, למשל 200 או 500

        public bool IsSuccess { get; set; } // האם הבדיקה הצליחה

        public int EndpointId { get; set; } // מפתח זר לנקודת הקצה

        public virtual Endpoint Endpoint { get; set; } = null!; // נקודת הקצה שנבדקה
    }
}
