
using System;

namespace Entities
{
    // עדכון בציר הזמן של אירוע תקלה
    public class IncidentUpdate
    {
        public int Id { get; set; } // מפתח ראשי

        public string Message { get; set; } = null!; // תוכן העדכון

        public DateTime CreatedAt { get; set; } // מועד יצירת העדכון

        public int IncidentId { get; set; } // מפתח זר לאירוע התקלה

        public virtual Incident Incident { get; set; } = null!; // התקלה שאליה העדכון שייך

        public int EngineerId { get; set; } // מזהה המהנדס שכתב את העדכון

        public virtual Engineer Engineer { get; set; } = null!; // המהנדס שכתב את העדכון
    }
}
