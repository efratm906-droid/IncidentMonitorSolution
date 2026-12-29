using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // מחלקה שמבצעת פעולות CRUD מול טבלת התקלות
    public class IncidentDAL : ICRUD<Incident>
    {
        private readonly MonitorContext _context;

        // קבלת החיבור למסד הנתונים
        public IncidentDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל התקלות כולל השירות והמהנדס האחראי
        public async Task<List<Incident>> GetAll()
        {
            return await _context.Incidents
                .Include(i => i.Service)
                .Include(i => i.AssignedEngineer)
                .ToListAsync();
        }

        // שליפת תקלה לפי מזהה
        public async Task<Incident?> GetById(int id)
        {
            return await _context.Incidents
                .Include(i => i.Service)
                .Include(i => i.AssignedEngineer)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        // שליפת תקלות לפי סטטוס
        public async Task<List<Incident>> GetByStatus(string status)
        {
            return await _context.Incidents
                .Include(i => i.Service)
                .Include(i => i.AssignedEngineer)
                .Where(i => i.Status == status)
                .ToListAsync();
        }

        // שליפת תקלות לפי חומרה
        public async Task<List<Incident>> GetBySeverity(int severity)
        {
            return await _context.Incidents
                .Include(i => i.Service)
                .Include(i => i.AssignedEngineer)
                .Where(i => i.Severity == severity)
                .ToListAsync();
        }

        // בדיקה אם השירות קיים
        public async Task<bool> ServiceExists(int serviceId)
        {
            return await _context.Services.AnyAsync(s => s.Id == serviceId);
        }

        // בדיקה אם המהנדס קיים
        public async Task<bool> EngineerExists(int engineerId)
        {
            return await _context.Engineers.AnyAsync(e => e.Id == engineerId);
        }

        // הוספת תקלה חדשה
        public async Task<Incident> Add(Incident entity)
        {
            await _context.Incidents.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון תקלה קיימת
        public async Task<Incident?> Update(int id, Incident entity)
        {
            var existingIncident = await _context.Incidents
                .FirstOrDefaultAsync(i => i.Id == id);

            if (existingIncident == null)
                return null;

            // עדכון השדות של התקלה
            _context.Entry(existingIncident).CurrentValues.SetValues(entity);

            await _context.SaveChangesAsync();

            return existingIncident;
        }

        // מחיקת תקלה לפי מזהה
        public async Task<bool> Delete(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null)
                return false;

            _context.Incidents.Remove(incident);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}