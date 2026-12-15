
using API.DTOs;
using BL.Services;
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentController : ControllerBase
    {
        private readonly IncidentBL _incidentBL;
        private readonly MonitorContext _context;

        private static readonly string[] ValidStatuses =
        {
            "Open", "Investigating", "Resolved"
        };

        // קבלת שכבת הלוגיקה העסקית ומסד הנתונים
        public IncidentController(
            IncidentBL incidentBL,
            MonitorContext context)
        {
            _incidentBL = incidentBL;
            _context = context;
        }

        // 1. שליפת כל התקלות דרך שכבת BL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Incident>>> GetAll()
        {
            return await _incidentBL.GetAll();
        }

        // 2. שליפת תקלה לפי מזהה דרך שכבת BL
        [HttpGet("{id}")]
        public async Task<ActionResult<Incident>> GetById(int id)
        {
            var incident = await _incidentBL.GetById(id);

            if (incident == null)
                return NotFound();

            return incident;
        }

        // 3. שליפת תקלות לפי סטטוס
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<Incident>>> GetByStatus(string status)
        {
            return await _context.Incidents
                .Where(i => i.Status == status)
                .ToListAsync();
        }

        // 4. שליפת תקלות לפי חומרה
        [HttpGet("severity/{severity}")]
        public async Task<ActionResult<IEnumerable<Incident>>> GetBySeverity(int severity)
        {
            return await _context.Incidents
                .Where(i => i.Severity == severity)
                .ToListAsync();
        }

        // 5. הוספת תקלה דרך שכבת BL
        [HttpPost]
        public async Task<ActionResult<Incident>> Post(IncidentDto dto)
        {
            if (!ValidStatuses.Contains(dto.Status))
                return BadRequest("Invalid status");

            if (!await _context.Services.AnyAsync(s => s.Id == dto.ServiceId))
                return BadRequest("Service not found");

            if (!await _context.Engineers.AnyAsync(e => e.Id == dto.AssignedEngineerId))
                return BadRequest("Engineer not found");

            var incident = new Incident
            {
                Title = dto.Title,
                Severity = dto.Severity,
                Status = dto.Status,
                OpenedAt = DateTime.Now,
                ResolvedAt = dto.Status == "Resolved" ? DateTime.Now : null,
                ServiceId = dto.ServiceId,
                AssignedEngineerId = dto.AssignedEngineerId
            };

            var createdIncident = await _incidentBL.Add(incident);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdIncident.Id },
                createdIncident);
        }

        // 6. עדכון תקלה דרך שכבת BL
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IncidentDto dto)
        {
            if (!ValidStatuses.Contains(dto.Status))
                return BadRequest("Invalid status");

            if (!await _context.Services.AnyAsync(s => s.Id == dto.ServiceId))
                return BadRequest("Service not found");

            if (!await _context.Engineers.AnyAsync(e => e.Id == dto.AssignedEngineerId))
                return BadRequest("Engineer not found");

            var existingIncident = await _incidentBL.GetById(id);

            if (existingIncident == null)
                return NotFound();

            var incident = new Incident
            {
                Id = id,
                Title = dto.Title,
                Severity = dto.Severity,
                Status = dto.Status,
                OpenedAt = existingIncident.OpenedAt,
                ResolvedAt = dto.Status == "Resolved"
                    ? existingIncident.ResolvedAt ?? DateTime.Now
                    : null,
                ServiceId = dto.ServiceId,
                AssignedEngineerId = dto.AssignedEngineerId
            };

            var updatedIncident = await _incidentBL.Update(id, incident);

            if (updatedIncident == null)
                return NotFound();

            return NoContent();
        }

        // 7. מחיקת תקלה דרך שכבת BL
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _incidentBL.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
