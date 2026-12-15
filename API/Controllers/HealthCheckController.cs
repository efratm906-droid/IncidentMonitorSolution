
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        private readonly MonitorContext _context;

        public HealthCheckController(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל בדיקות התקינות כולל נקודת הקצה והשירות
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HealthCheck>>> GetAll()
        {
            var checks = await _context.HealthChecks
                .Include(h => h.Endpoint)
                .ThenInclude(e => e.Service)
                .ToListAsync();

            return Ok(checks);
        }

        // שליפת בדיקת תקינות לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<HealthCheck>> GetById(int id)
        {
            var check = await _context.HealthChecks
                .Include(h => h.Endpoint)
                .ThenInclude(e => e.Service)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (check == null)
                return NotFound();

            return Ok(check);
        }

        // שליפת בדיקות תקינות לפי נקודת קצה
        [HttpGet("endpoint/{endpointId}")]
        public async Task<ActionResult<IEnumerable<HealthCheck>>> GetByEndpoint(int endpointId)
        {
            bool endpointExists = await _context.Endpoints
                .AnyAsync(e => e.Id == endpointId);

            if (!endpointExists)
                return NotFound("Endpoint not found.");

            var checks = await _context.HealthChecks
                .Include(h => h.Endpoint)
                .Where(h => h.EndpointId == endpointId)
                .OrderByDescending(h => h.CheckedAt)
                .ToListAsync();

            return Ok(checks);
        }

        // הוספת בדיקת תקינות
        [HttpPost]
        public async Task<ActionResult<HealthCheck>> Post(HealthCheck healthCheck)
        {
            bool endpointExists = await _context.Endpoints
                .AnyAsync(e => e.Id == healthCheck.EndpointId);

            if (!endpointExists)
                return BadRequest("Endpoint not found.");

            if (healthCheck.ResponseTimeMs < 0)
                return BadRequest("Response time cannot be negative.");

            if (healthCheck.StatusCode < 0 || healthCheck.StatusCode > 599)
                return BadRequest("Invalid HTTP status code.");

            healthCheck.Id = 0;
            healthCheck.Endpoint = null;

            _context.HealthChecks.Add(healthCheck);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = healthCheck.Id },
                healthCheck);
        }

        // עדכון בדיקת תקינות
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, HealthCheck updatedCheck)
        {
            var check = await _context.HealthChecks.FindAsync(id);

            if (check == null)
                return NotFound();

            bool endpointExists = await _context.Endpoints
                .AnyAsync(e => e.Id == updatedCheck.EndpointId);

            if (!endpointExists)
                return BadRequest("Endpoint not found.");

            if (updatedCheck.ResponseTimeMs < 0)
                return BadRequest("Response time cannot be negative.");

            if (updatedCheck.StatusCode < 0 || updatedCheck.StatusCode > 599)
                return BadRequest("Invalid HTTP status code.");

            check.CheckedAt = updatedCheck.CheckedAt;
            check.ResponseTimeMs = updatedCheck.ResponseTimeMs;
            check.StatusCode = updatedCheck.StatusCode;
            check.IsSuccess = updatedCheck.IsSuccess;
            check.EndpointId = updatedCheck.EndpointId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // מחיקת בדיקת תקינות
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var check = await _context.HealthChecks.FindAsync(id);

            if (check == null)
                return NotFound();

            _context.HealthChecks.Remove(check);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
