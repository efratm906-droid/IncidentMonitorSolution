using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EndpointController : ControllerBase
    {
        private readonly EndpointBL _bl;

        public EndpointController(EndpointBL bl)
        {
            _bl = bl;
        }

        // שליפת הכול
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EndpointDTO>>> GetAll()
        {
            return await _bl.GetAll();
        }

        // שליפה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<EndpointDTO>> GetById(int id)
        {
            var item = await _bl.GetById(id);

            if (item == null)
                return NotFound();

            return item;
        }

        // שליפה לפי שירות
        [HttpGet("service/{serviceId}")]
        public async Task<ActionResult<IEnumerable<EndpointDTO>>> GetByService(int serviceId)
        {
            return await _bl.GetByService(serviceId);
        }

        // הוספה
        [HttpPost]
        public async Task<ActionResult<EndpointDTO>> Post(EndpointDTO dto)
        {
            if (!await _bl.ServiceExists(dto.ServiceId))
                return BadRequest("Service does not exist.");

            var created = await _bl.Add(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // עדכון
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, EndpointDTO dto)
        {
            if (!await _bl.ServiceExists(dto.ServiceId))
                return BadRequest("Service does not exist.");

            if (!await _bl.Update(id, dto))
                return NotFound();

            return NoContent();
        }

        // מחיקה
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _bl.HasHealthChecks(id))
                return Conflict("Cannot delete an endpoint that has health checks.");

            if (!await _bl.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}