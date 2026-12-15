
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    // נקודת קצה (כתובת) של שירות, למשל /login
    public class Endpoint
    {
        public int Id { get; set; } // מפתח ראשי

        [Required] // חובה להזין כתובת
        [MaxLength(200)] // עד 200 תווים
        public string Path { get; set; } = null!;

        [Required] // חובה לציין שיטת HTTP
        [MaxLength(10)] // למשל GET או POST
        public string HttpMethod { get; set; } = null!;

        public int ServiceId { get; set; } // מפתח זר לשירות

        public virtual Service Service { get; set; } = null!; // ניווט לשירות שאליו נקודת הקצה שייכת
    }
}
