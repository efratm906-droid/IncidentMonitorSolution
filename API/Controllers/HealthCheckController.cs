using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        private readonly HealthCheckBL _bl;

        public HealthCheckController(HealthCheckBL bl)
        {
            _bl = bl;
        }

        // שליפת הכול
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HealthCheckDTO>>> GetAll()
        {
            return await _bl.GetAll();
        }

        // שליפה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<HealthCheckDTO>> GetById(int id)
        {
            var item = await _bl.GetById(id);

            if (item == null)
                return NotFound();

            return item;
        }

        // שליפה לפי נקודת קצה
        [HttpGet("endpoint/{endpointId}")]
        public async Task<ActionResult<IEnumerable<HealthCheckDTO>>> GetByEndpoint(int endpointId)
        {
            if (!await _bl.EndpointExists(endpointId))
                return NotFound("Endpoint not found.");

            return await _bl.GetByEndpoint(endpointId);
        }

        // הוספה
        [HttpPost]
        public async Task<ActionResult<HealthCheckDTO>> Post(HealthCheckDTO dto)
        {
            if (!await _bl.EndpointExists(dto.EndpointId))
                return BadRequest("Endpoint not found.");

            var created = await _bl.Add(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // עדכון
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, HealthCheckDTO dto)
        {
            if (!await _bl.EndpointExists(dto.EndpointId))
                return BadRequest("Endpoint not found.");

            if (!await _bl.Update(id, dto))
                return NotFound();

            return NoContent();
        }

        // מחיקה
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _bl.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}