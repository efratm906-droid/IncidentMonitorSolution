using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // פעולות CRUD מול הטבלה של בדיקות התקינות
    public class HealthCheckDAL : ICRUD<HealthCheck>
    {
        private readonly MonitorContext _context;

        public HealthCheckDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת הכול
        public async Task<List<HealthCheck>> GetAll()
        {
            return await _context.HealthChecks
                .Include(x => x.Endpoint)
                .ToListAsync();
        }

        // שליפה לפי מזהה
        public async Task<HealthCheck?> GetById(int id)
        {
            return await _context.HealthChecks
                .Include(x => x.Endpoint)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // שליפת בדיקות תקינות לפי נקודת קצה, מהחדשה לישנה
        public async Task<List<HealthCheck>> GetByEndpoint(int endpointId)
        {
            return await _context.HealthChecks
                .Include(x => x.Endpoint)
                .Where(x => x.EndpointId == endpointId)
                .OrderByDescending(x => x.CheckedAt)
                .ToListAsync();
        }

        // בדיקה אם נקודת הקצה קיימת
        public async Task<bool> EndpointExists(int endpointId)
        {
            return await _context.Endpoints.AnyAsync(e => e.Id == endpointId);
        }

        // הוספה
        public async Task<HealthCheck> Add(HealthCheck entity)
        {
            await _context.HealthChecks.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון
        public async Task<HealthCheck?> Update(int id, HealthCheck entity)
        {
            var existing = await _context.HealthChecks.FindAsync(id);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            var existing = await _context.HealthChecks.FindAsync(id);

            if (existing == null)
                return false;

            _context.HealthChecks.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}