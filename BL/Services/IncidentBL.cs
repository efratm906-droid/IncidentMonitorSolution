
using DAL.Repositories;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית לניהול תקלות
    public class IncidentBL
    {
        private readonly IncidentDAL _incidentDAL;

        // קבלת שכבת הגישה לנתונים
        public IncidentBL(IncidentDAL incidentDAL)
        {
            _incidentDAL = incidentDAL;
        }

        // שליפת כל התקלות
        public async Task<List<Incident>> GetAll()
        {
            return await _incidentDAL.GetAll();
        }

        // שליפת תקלה לפי מזהה
        public async Task<Incident?> GetById(int id)
        {
            return await _incidentDAL.GetById(id);
        }

        // הוספת תקלה חדשה
        public async Task<Incident> Add(Incident incident)
        {
            // בדיקת תקינות בסיסית
            if (string.IsNullOrWhiteSpace(incident.Title))
                throw new ArgumentException("Incident title is required.");

            if (incident.Severity < 1 || incident.Severity > 3)
                throw new ArgumentException("Severity must be between 1 and 3.");

            if (string.IsNullOrWhiteSpace(incident.Status))
                incident.Status = "Open";

            return await _incidentDAL.Add(incident);
        }

        // עדכון תקלה קיימת
        public async Task<Incident?> Update(int id, Incident incident)
        {
            if (string.IsNullOrWhiteSpace(incident.Title))
                throw new ArgumentException("Incident title is required.");

            if (incident.Severity < 1 || incident.Severity > 3)
                throw new ArgumentException("Severity must be between 1 and 3.");

            return await _incidentDAL.Update(id, incident);
        }

        // מחיקת תקלה
        public async Task<bool> Delete(int id)
        {
            return await _incidentDAL.Delete(id);
        }
    }
}
