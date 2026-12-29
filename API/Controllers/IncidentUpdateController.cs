using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentUpdateController : ControllerBase
    {
        private readonly IncidentUpdateBL _bl;

        public IncidentUpdateController(IncidentUpdateBL bl)
        {
            _bl = bl;
        }

        // שליפת הכול
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncidentUpdateDTO>>> GetAll()
        {
            return await _bl.GetAll();
        }

        // שליפה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<IncidentUpdateDTO>> GetById(int id)
        {
            var item = await _bl.GetById(id);

            if (item == null)
                return NotFound();

            return item;
        }

        // שליפה לפי תקלה
        [HttpGet("incident/{incidentId}")]
        public async Task<ActionResult<IEnumerable<IncidentUpdateDTO>>> GetByIncident(int incidentId)
        {
            if (!await _bl.IncidentExists(incidentId))
                return NotFound("Incident not found.");

            return await _bl.GetByIncident(incidentId);
        }

        // הוספה
        [HttpPost]
        public async Task<ActionResult<IncidentUpdateDTO>> Post(IncidentUpdateDTO dto)
        {
            string? error = await _bl.Validate(dto);

            if (error != null)
                return BadRequest(error);

            var created = await _bl.Add(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // עדכון
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IncidentUpdateDTO dto)
        {
            string? error = await _bl.Validate(dto);

            if (error != null)
                return BadRequest(error);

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