
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineerController : ControllerBase
    {
        private readonly MonitorContext _context;

        public EngineerController(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל המהנדסים כולל ערוץ ההתראות
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Engineer>>> GetAll()
        {
            var engineers = await _context.Engineers
                .Include(e => e.PreferredChannel)
                .ToListAsync();

            return Ok(engineers);
        }

        // שליפת מהנדס לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<Engineer>> GetById(int id)
        {
            var engineer = await _context.Engineers
                .Include(e => e.PreferredChannel)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (engineer == null)
                return NotFound();

            return Ok(engineer);
        }

        // שליפת מהנדסים שנמצאים בכוננות
        [HttpGet("on-call")]
        public async Task<ActionResult<IEnumerable<Engineer>>> GetOnCall()
        {
            var engineers = await _context.Engineers
                .Include(e => e.PreferredChannel)
                .Where(e => e.IsOnCall)
                .ToListAsync();

            return Ok(engineers);
        }

        // הוספת מהנדס
        [HttpPost]
        public async Task<ActionResult<Engineer>> Post(Engineer engineer)
        {
            // בדיקת תקינות ערוץ ההתראות
            if (engineer.PreferredChannelId.HasValue)
            {
                bool exists = await _context.NotificationChannels
                    .AnyAsync(c => c.Id == engineer.PreferredChannelId.Value);

                if (!exists)
                    return BadRequest("Notification channel not found.");
            }

            // בדיקת כתובת מייל כפולה
            bool emailExists = await _context.Engineers
                .AnyAsync(e => e.Email == engineer.Email);

            if (emailExists)
                return Conflict("Email already exists.");

            engineer.Id = 0;

            _context.Engineers.Add(engineer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = engineer.Id },
                engineer);
        }

        // עדכון מהנדס
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Engineer updatedEngineer)
        {
            var engineer = await _context.Engineers.FindAsync(id);

            if (engineer == null)
                return NotFound();

            if (updatedEngineer.PreferredChannelId.HasValue)
            {
                bool channelExists = await _context.NotificationChannels
                    .AnyAsync(c => c.Id == updatedEngineer.PreferredChannelId.Value);

                if (!channelExists)
                    return BadRequest("Notification channel not found.");
            }

            bool emailExists = await _context.Engineers
                .AnyAsync(e => e.Email == updatedEngineer.Email && e.Id != id);

            if (emailExists)
                return Conflict("Email already exists.");

            engineer.FirstName = updatedEngineer.FirstName;
            engineer.LastName = updatedEngineer.LastName;
            engineer.Email = updatedEngineer.Email;
            engineer.IsOnCall = updatedEngineer.IsOnCall;
            engineer.SlackHandle = updatedEngineer.SlackHandle;
            engineer.PreferredChannelId = updatedEngineer.PreferredChannelId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // מחיקת מהנדס
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var engineer = await _context.Engineers.FindAsync(id);

            if (engineer == null)
                return NotFound();

            // בדיקה אם המהנדס משויך לתקלות
            bool hasIncidents = await _context.Incidents
                .AnyAsync(i => i.AssignedEngineerId == id);

            // בדיקה אם המהנדס כתב עדכוני תקלות
            bool hasUpdates = await _context.IncidentUpdates
                .AnyAsync(u => u.EngineerId == id);

            if (hasIncidents || hasUpdates)
                return Conflict("Cannot delete an engineer connected to incidents or updates.");

            _context.Engineers.Remove(engineer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
