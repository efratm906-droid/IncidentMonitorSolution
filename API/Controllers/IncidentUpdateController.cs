
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentUpdateController : ControllerBase
    {
        private readonly MonitorContext _context;

        public IncidentUpdateController(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל עדכוני התקלות כולל התקלה והמהנדס
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncidentUpdate>>> GetAll()
        {
            var updates = await _context.IncidentUpdates
                .Include(u => u.Incident)
                .Include(u => u.Engineer)
                .ToListAsync();

            return Ok(updates);
        }

        // שליפת עדכון לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<IncidentUpdate>> GetById(int id)
        {
            var update = await _context.IncidentUpdates
                .Include(u => u.Incident)
                .Include(u => u.Engineer)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
                return NotFound();

            return Ok(update);
        }

        // שליפת עדכונים לפי תקלה
        [HttpGet("incident/{incidentId}")]
        public async Task<ActionResult<IEnumerable<IncidentUpdate>>> GetByIncident(int incidentId)
        {
            bool incidentExists = await _context.Incidents
                .AnyAsync(i => i.Id == incidentId);

            if (!incidentExists)
                return NotFound("Incident not found.");

            var updates = await _context.IncidentUpdates
                .Include(u => u.Engineer)
                .Where(u => u.IncidentId == incidentId)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return Ok(updates);
        }

        // הוספת עדכון לתקלה
        [HttpPost]
        public async Task<ActionResult<IncidentUpdate>> Post(IncidentUpdate update)
        {
            bool incidentExists = await _context.Incidents
                .AnyAsync(i => i.Id == update.IncidentId);

            if (!incidentExists)
                return BadRequest("Incident not found.");

            bool engineerExists = await _context.Engineers
                .AnyAsync(e => e.Id == update.EngineerId);

            if (!engineerExists)
                return BadRequest("Engineer not found.");

            if (string.IsNullOrWhiteSpace(update.Message))
                return BadRequest("Message is required.");

            update.Id = 0;
            update.Incident = null;
            update.Engineer = null;

            if (update.CreatedAt == default)
                update.CreatedAt = DateTime.UtcNow;

            _context.IncidentUpdates.Add(update);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = update.Id },
                update);
        }

        // עדכון עדכון קיים
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IncidentUpdate updatedUpdate)
        {
            var update = await _context.IncidentUpdates.FindAsync(id);

            if (update == null)
                return NotFound();

            bool incidentExists = await _context.Incidents
                .AnyAsync(i => i.Id == updatedUpdate.IncidentId);

            if (!incidentExists)
                return BadRequest("Incident not found.");

            bool engineerExists = await _context.Engineers
                .AnyAsync(e => e.Id == updatedUpdate.EngineerId);

            if (!engineerExists)
                return BadRequest("Engineer not found.");

            if (string.IsNullOrWhiteSpace(updatedUpdate.Message))
                return BadRequest("Message is required.");

            update.Message = updatedUpdate.Message;
            update.CreatedAt = updatedUpdate.CreatedAt;
            update.IncidentId = updatedUpdate.IncidentId;
            update.EngineerId = updatedUpdate.EngineerId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // מחיקת עדכון
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var update = await _context.IncidentUpdates.FindAsync(id);

            if (update == null)
                return NotFound();

            _context.IncidentUpdates.Remove(update);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
