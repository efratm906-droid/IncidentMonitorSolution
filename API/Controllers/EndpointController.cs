
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EndpointModel = Entities.Endpoint;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EndpointController : ControllerBase
    {
        private readonly MonitorContext _context;

        public EndpointController(MonitorContext context)
        {
            _context = context;
        }

        // שליפת כל נקודות הקצה
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EndpointModel>>> GetAll()
        {
            return await _context.Endpoints
                .Include(e => e.Service)
                .ToListAsync();
        }

        // שליפת נקודת קצה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<EndpointModel>> GetById(int id)
        {
            var endpoint = await _context.Endpoints
                .Include(e => e.Service)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (endpoint == null)
                return NotFound();

            return endpoint;
        }

        // שליפת נקודות קצה לפי שירות
        [HttpGet("service/{serviceId}")]
        public async Task<ActionResult<IEnumerable<EndpointModel>>> GetByService(int serviceId)
        {
            return await _context.Endpoints
                .Include(e => e.Service)
                .Where(e => e.ServiceId == serviceId)
                .ToListAsync();
        }

        // הוספת נקודת קצה
        [HttpPost]
        public async Task<ActionResult<EndpointModel>> Add(EndpointModel endpoint)
        {
            var serviceExists = await _context.Services
                .AnyAsync(s => s.Id == endpoint.ServiceId);

            if (!serviceExists)
                return BadRequest("Service does not exist.");

            _context.Endpoints.Add(endpoint);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = endpoint.Id },
                endpoint);
        }

        // עדכון נקודת קצה
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EndpointModel endpoint)
        {
            if (id != endpoint.Id)
                return BadRequest();

            var existingEndpoint = await _context.Endpoints.FindAsync(id);

            if (existingEndpoint == null)
                return NotFound();

            var serviceExists = await _context.Services
                .AnyAsync(s => s.Id == endpoint.ServiceId);

            if (!serviceExists)
                return BadRequest("Service does not exist.");

            existingEndpoint.Path = endpoint.Path;
            existingEndpoint.HttpMethod = endpoint.HttpMethod;
            existingEndpoint.ServiceId = endpoint.ServiceId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // מחיקת נקודת קצה
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var endpoint = await _context.Endpoints.FindAsync(id);

            if (endpoint == null)
                return NotFound();

            var hasHealthChecks = await _context.HealthChecks
                .AnyAsync(h => h.EndpointId == id);

            if (hasHealthChecks)
                return BadRequest("Cannot delete an endpoint that has health checks.");

            _context.Endpoints.Remove(endpoint);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
