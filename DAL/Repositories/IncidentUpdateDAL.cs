using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // פעולות CRUD מול הטבלה של עדכוני התקלות
    public class IncidentUpdateDAL : ICRUD<IncidentUpdate>
    {
        private readonly MonitorContext _context;

        public IncidentUpdateDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת הכול
        public async Task<List<IncidentUpdate>> GetAll()
        {
            return await _context.IncidentUpdates
                .Include(x => x.Incident)
                .Include(x => x.Engineer)
                .ToListAsync();
        }

        // שליפה לפי מזהה
        public async Task<IncidentUpdate?> GetById(int id)
        {
            return await _context.IncidentUpdates
                .Include(x => x.Incident)
                .Include(x => x.Engineer)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // שליפת עדכונים לפי תקלה, מהחדש לישן
        public async Task<List<IncidentUpdate>> GetByIncident(int incidentId)
        {
            return await _context.IncidentUpdates
                .Include(x => x.Incident)
                .Include(x => x.Engineer)
                .Where(x => x.IncidentId == incidentId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // בדיקה אם התקלה קיימת
        public async Task<bool> IncidentExists(int incidentId)
        {
            return await _context.Incidents.AnyAsync(i => i.Id == incidentId);
        }

        // בדיקה אם המהנדס קיים
        public async Task<bool> EngineerExists(int engineerId)
        {
            return await _context.Engineers.AnyAsync(e => e.Id == engineerId);
        }

        // הוספה
        public async Task<IncidentUpdate> Add(IncidentUpdate entity)
        {
            await _context.IncidentUpdates.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון
        public async Task<IncidentUpdate?> Update(int id, IncidentUpdate entity)
        {
            var existing = await _context.IncidentUpdates.FindAsync(id);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            var existing = await _context.IncidentUpdates.FindAsync(id);

            if (existing == null)
                return false;

            _context.IncidentUpdates.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}