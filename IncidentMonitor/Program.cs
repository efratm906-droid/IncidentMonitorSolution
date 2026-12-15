
using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace IncidentMonitor
{
    public class Program
    {
        static void Main(string[] args)
        {
            // יצירת חיבור למסד הנתונים
            using var context = new MonitorContext();

            // הפעלת כל המיגרציות שעדיין לא הוחלו
            context.Database.Migrate();

            // בדיקה אם כבר קיימים נתונים כדי למנוע כפילויות
            if (context.Services.Any())
            {
                Console.WriteLine("Data already exists in the database.");
                PrintCounts(context);
                return;
            }

            // שירותים
            var sv1 = new Service { ServiceName = "Auth API", Description = "התחברות ואימות משתמשים", Environment = "Production" };
            var sv2 = new Service { ServiceName = "Payments API", Description = "סליקת תשלומים", Environment = "Production" };
            var sv3 = new Service { ServiceName = "Search Service", Description = "חיפוש מוצרים", Environment = "Staging" };
            context.Services.AddRange(sv1, sv2, sv3);

            // נקודות קצה
            var ep1 = new Endpoint { Path = "/login", HttpMethod = "POST", Service = sv1 };
            var ep2 = new Endpoint { Path = "/charge", HttpMethod = "POST", Service = sv2 };
            var ep3 = new Endpoint { Path = "/search", HttpMethod = "GET", Service = sv3 };
            context.Endpoints.AddRange(ep1, ep2, ep3);

            // בדיקות תקינות
            var hc1 = new HealthCheck { Endpoint = ep1, CheckedAt = new DateTime(2026, 11, 18, 9, 0, 0), ResponseTimeMs = 120, StatusCode = 200, IsSuccess = true };
            var hc2 = new HealthCheck { Endpoint = ep2, CheckedAt = new DateTime(2026, 11, 18, 9, 1, 0), ResponseTimeMs = 2400, StatusCode = 500, IsSuccess = false };
            var hc3 = new HealthCheck { Endpoint = ep3, CheckedAt = new DateTime(2026, 11, 18, 9, 2, 0), ResponseTimeMs = 90, StatusCode = 200, IsSuccess = true };
            context.HealthChecks.AddRange(hc1, hc2, hc3);

            // מהנדסים
            var en1 = new Engineer { FirstName = "Dana", LastName = "Levi", Email = "dana@example.com", IsOnCall = true };
            var en2 = new Engineer { FirstName = "Noam", LastName = "Cohen", Email = "noam@example.com", IsOnCall = false };
            var en3 = new Engineer { FirstName = "Maya", LastName = "Katz", Email = "maya@example.com", IsOnCall = true };
            context.Engineers.AddRange(en1, en2, en3);

            // אירועי תקלה
            var in1 = new Incident { Title = "Payments API returns 500 errors", Severity = 1, Status = "Open", OpenedAt = new DateTime(2026, 11, 18, 9, 5, 0), Service = sv2, AssignedEngineer = en1 };
            var in2 = new Incident { Title = "Slow login responses", Severity = 2, Status = "Investigating", OpenedAt = new DateTime(2026, 11, 17, 14, 0, 0), Service = sv1, AssignedEngineer = en3 };
            var in3 = new Incident { Title = "Search index is outdated", Severity = 3, Status = "Resolved", OpenedAt = new DateTime(2026, 11, 16, 10, 0, 0), ResolvedAt = new DateTime(2026, 11, 16, 12, 30, 0), Service = sv3, AssignedEngineer = en2 };
            context.Incidents.AddRange(in1, in2, in3);

            // עדכונים בציר הזמן של האירועים
            var up1 = new IncidentUpdate { Incident = in1, Engineer = en1, Message = "התחלנו בדיקה של לוגי השרת", CreatedAt = new DateTime(2026, 11, 18, 9, 10, 0) };
            var up2 = new IncidentUpdate { Incident = in2, Engineer = en3, Message = "נמצא עומס על מסד הנתונים", CreatedAt = new DateTime(2026, 11, 17, 14, 30, 0) };
            var up3 = new IncidentUpdate { Incident = in3, Engineer = en2, Message = "האינדקס נבנה מחדש, התקלה נפתרה", CreatedAt = new DateTime(2026, 11, 16, 12, 30, 0) };
            context.IncidentUpdates.AddRange(up1, up2, up3);

            // שמירת הנתונים
            context.SaveChanges();

            Console.WriteLine("Data was added successfully!");
            PrintCounts(context);
        }

        // הדפסת מספר הרשומות בכל טבלה
        static void PrintCounts(MonitorContext context)
        {
            Console.WriteLine($"Services: {context.Services.Count()}");
            Console.WriteLine($"Endpoints: {context.Endpoints.Count()}");
            Console.WriteLine($"HealthChecks: {context.HealthChecks.Count()}");
            Console.WriteLine($"Engineers: {context.Engineers.Count()}");
            Console.WriteLine($"Incidents: {context.Incidents.Count()}");
            Console.WriteLine($"IncidentUpdates: {context.IncidentUpdates.Count()}");
            Console.WriteLine($"NotificationChannels: {context.NotificationChannels.Count()}");
        }
    }
}
