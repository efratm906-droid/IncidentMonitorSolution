
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    // שירות במערכת שאנחנו מנטרים, למשל Payments API
    public class Service
    {
        public int Id { get; set; } // מפתח ראשי

        [Required] // חובה להזין שם לשירות
        [MaxLength(100)] // שם השירות מוגבל ל-100 תווים
        public string ServiceName { get; set; } = null!;

        public string Description { get; set; } = null!; // תיאור השירות

        public string Environment { get; set; } = null!; // סביבת העבודה: Production / Staging
    }
}
