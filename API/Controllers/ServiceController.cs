
using DAL;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly MonitorContext _context;

        public ServiceController(MonitorContext context)
        {
            _context = context;
        }

        // 1. שליפת כל השירותים
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetAll()
        {
            return await _context.Services.ToListAsync();
        }

        // 2. שליפת שירות לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<Service>> GetById(int id)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                return NotFound();

            return service;
        }

        // 3. הוספת שירות
        [HttpPost]
        public async Task<ActionResult<Service>> Post(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = service.Id },
                service);
        }

        // 4. עדכון שירות
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Service updatedService)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            service.ServiceName = updatedService.ServiceName;
            service.Description = updatedService.Description;
            service.Environment = updatedService.Environment;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. מחיקת שירות
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
