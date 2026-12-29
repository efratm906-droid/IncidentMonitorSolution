using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // פעולות CRUD מול הטבלה של נקודות הקצה
    public class EndpointDAL : ICRUD<Endpoint>
    {
        private readonly MonitorContext _context;

        public EndpointDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת הכול
        public async Task<List<Endpoint>> GetAll()
        {
            return await _context.Endpoints
                .Include(x => x.Service)
                .ToListAsync();
        }

        // שליפה לפי מזהה
        public async Task<Endpoint?> GetById(int id)
        {
            return await _context.Endpoints
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // שליפת נקודות קצה לפי שירות
        public async Task<List<Endpoint>> GetByService(int serviceId)
        {
            return await _context.Endpoints
                .Include(x => x.Service)
                .Where(x => x.ServiceId == serviceId)
                .ToListAsync();
        }

        // בדיקה אם השירות קיים
        public async Task<bool> ServiceExists(int serviceId)
        {
            return await _context.Services.AnyAsync(s => s.Id == serviceId);
        }

        // בדיקה אם יש בדיקות תקינות המשויכות לנקודת הקצה
        public async Task<bool> HasHealthChecks(int id)
        {
            return await _context.HealthChecks.AnyAsync(h => h.EndpointId == id);
        }

        // הוספה
        public async Task<Endpoint> Add(Endpoint entity)
        {
            await _context.Endpoints.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון
        public async Task<Endpoint?> Update(int id, Endpoint entity)
        {
            var existing = await _context.Endpoints.FindAsync(id);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            var existing = await _context.Endpoints.FindAsync(id);

            if (existing == null)
                return false;

            _context.Endpoints.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}