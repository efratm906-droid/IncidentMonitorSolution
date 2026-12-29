using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // פעולות CRUD מול הטבלה של השירותים
    public class ServiceDAL : ICRUD<Service>
    {
        private readonly MonitorContext _context;

        public ServiceDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת הכול
        public async Task<List<Service>> GetAll()
        {
            return await _context.Services
                .ToListAsync();
        }

        // שליפה לפי מזהה
        public async Task<Service?> GetById(int id)
        {
            return await _context.Services
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // ספירת התקלות שעדיין לא נפתרו, לפי מזהה שירות
        public async Task<Dictionary<int, int>> GetActiveIncidentCounts()
        {
            return await _context.Incidents
                .Where(i => i.Status != "Resolved")
                .GroupBy(i => i.ServiceId)
                .Select(g => new { ServiceId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ServiceId, x => x.Count);
        }

        // בדיקה אם יש תקלות המשויכות לשירות
        public async Task<bool> HasIncidents(int id)
        {
            return await _context.Incidents.AnyAsync(i => i.ServiceId == id);
        }

        // הוספה
        public async Task<Service> Add(Service entity)
        {
            await _context.Services.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון
        public async Task<Service?> Update(int id, Service entity)
        {
            var existing = await _context.Services.FindAsync(id);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            var existing = await _context.Services.FindAsync(id);

            if (existing == null)
                return false;

            _context.Services.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}