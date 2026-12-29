using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // פעולות CRUD מול הטבלה של ערוצי ההתראות
    public class NotificationChannelDAL : ICRUD<NotificationChannel>
    {
        private readonly MonitorContext _context;

        public NotificationChannelDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת הכול
        public async Task<List<NotificationChannel>> GetAll()
        {
            return await _context.NotificationChannels
                .Include(x => x.Engineers)
                .ToListAsync();
        }

        // שליפה לפי מזהה
        public async Task<NotificationChannel?> GetById(int id)
        {
            return await _context.NotificationChannels
                .Include(x => x.Engineers)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // בדיקה אם השם קיים אצל ערוץ אחר
        public async Task<bool> NameExists(string name, int exceptId)
        {
            return await _context.NotificationChannels
                .AnyAsync(x => x.Name == name && x.Id != exceptId);
        }

        // הוספה
        public async Task<NotificationChannel> Add(NotificationChannel entity)
        {
            await _context.NotificationChannels.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון
        public async Task<NotificationChannel?> Update(int id, NotificationChannel entity)
        {
            var existing = await _context.NotificationChannels.FindAsync(id);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            var existing = await _context.NotificationChannels.FindAsync(id);

            if (existing == null)
                return false;

            _context.NotificationChannels.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}