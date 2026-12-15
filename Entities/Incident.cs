
using System;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    // אירוע תקלה במערכת
    public class Incident
    {
        public int Id { get; set; } // מפתח ראשי

        [Required] // חובה להזין כותרת לתקלה
        [MaxLength(200)] // עד 200 תווים
        public string Title { get; set; } = null!;

        public int Severity { get; set; } // חומרה: 1 קריטי, 2 בינוני, 3 נמוך

        public string Status { get; set; } = null!; // מצב התקלה: Open / Investigating / Resolved

        public DateTime OpenedAt { get; set; } // מועד פתיחת התקלה

        public DateTime? ResolvedAt { get; set; } // מועד פתרון התקלה, ריק אם טרם נפתרה

        public int ServiceId { get; set; } // מפתח זר לשירות שבו התרחשה התקלה

        public virtual Service Service { get; set; } = null!; // השירות שאליו התקלה שייכת

        public int AssignedEngineerId { get; set; } // מפתח זר למהנדס האחראי

        public virtual Engineer AssignedEngineer { get; set; } = null!; // המהנדס שמטפל בתקלה
    }
}
