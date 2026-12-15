
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationChannelController : ControllerBase
    {
        private readonly MonitorContext _context;

        public NotificationChannelController(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל ערוצי ההתראות
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationChannel>>> GetAll()
        {
            var channels = await _context.NotificationChannels
                .Include(c => c.Engineers)
                .ToListAsync();

            return Ok(channels);
        }

        // שליפת ערוץ התראות לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationChannel>> GetById(int id)
        {
            var channel = await _context.NotificationChannels
                .Include(c => c.Engineers)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (channel == null)
                return NotFound();

            return Ok(channel);
        }

        // הוספת ערוץ התראות
        [HttpPost]
        public async Task<ActionResult<NotificationChannel>> Post(NotificationChannel channel)
        {
            bool nameExists = await _context.NotificationChannels
                .AnyAsync(c => c.Name == channel.Name);

            if (nameExists)
                return Conflict("Notification channel name already exists.");

            channel.Id = 0;
            channel.Engineers = new List<Engineer>();

            _context.NotificationChannels.Add(channel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = channel.Id },
                channel);
        }

        // עדכון ערוץ התראות
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, NotificationChannel updatedChannel)
        {
            var channel = await _context.NotificationChannels.FindAsync(id);

            if (channel == null)
                return NotFound();

            bool nameExists = await _context.NotificationChannels
                .AnyAsync(c => c.Name == updatedChannel.Name && c.Id != id);

            if (nameExists)
                return Conflict("Notification channel name already exists.");

            channel.Name = updatedChannel.Name;
            channel.IsEnabled = updatedChannel.IsEnabled;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // מחיקת ערוץ התראות
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var channel = await _context.NotificationChannels.FindAsync(id);

            if (channel == null)
                return NotFound();

            // הקשר מוגדר ב-Fluent API כ-SetNull
            // מחיקת הערוץ תאפס את PreferredChannelId של המהנדסים
            _context.NotificationChannels.Remove(channel);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
