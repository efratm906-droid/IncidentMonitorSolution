using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    // מחלקה שמבצעת פעולות CRUD מול טבלת המהנדסים
    public class EngineerDAL : ICRUD<Engineer>
    {
        private readonly MonitorContext _context;

        // קבלת החיבור למסד הנתונים
        public EngineerDAL(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל המהנדסים כולל ערוץ ההתראות
        public async Task<List<Engineer>> GetAll()
        {
            return await _context.Engineers
                .Include(e => e.PreferredChannel)
                .ToListAsync();
        }

        // שליפת מהנדס לפי מזהה
        public async Task<Engineer?> GetById(int id)
        {
            return await _context.Engineers
                .Include(e => e.PreferredChannel)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // שליפת מהנדסים שנמצאים בכוננות
        public async Task<List<Engineer>> GetOnCall()
        {
            return await _context.Engineers
                .Include(e => e.PreferredChannel)
                .Where(e => e.IsOnCall)
                .ToListAsync();
        }

        // בדיקה אם ערוץ ההתראות קיים
        public async Task<bool> ChannelExists(int channelId)
        {
            return await _context.NotificationChannels.AnyAsync(c => c.Id == channelId);
        }

        // בדיקה אם המייל קיים אצל מהנדס אחר
        public async Task<bool> EmailExists(string email, int exceptId)
        {
            return await _context.Engineers
                .AnyAsync(e => e.Email == email && e.Id != exceptId);
        }

        // בדיקה אם המהנדס משויך לתקלות או כתב עדכונים
        public async Task<bool> IsInUse(int id)
        {
            return await _context.Incidents.AnyAsync(i => i.AssignedEngineerId == id)
                || await _context.IncidentUpdates.AnyAsync(u => u.EngineerId == id);
        }

        // הוספת מהנדס חדש
        public async Task<Engineer> Add(Engineer entity)
        {
            await _context.Engineers.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // עדכון מהנדס קיים
        public async Task<Engineer?> Update(int id, Engineer entity)
        {
            var existingEngineer = await _context.Engineers
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEngineer == null)
                return null;

            // עדכון השדות של המהנדס
            _context.Entry(existingEngineer).CurrentValues.SetValues(entity);

            await _context.SaveChangesAsync();

            return existingEngineer;
        }

        // מחיקת מהנדס לפי מזהה
        public async Task<bool> Delete(int id)
        {
            var engineer = await _context.Engineers.FindAsync(id);

            if (engineer == null)
                return false;

            _context.Engineers.Remove(engineer);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}