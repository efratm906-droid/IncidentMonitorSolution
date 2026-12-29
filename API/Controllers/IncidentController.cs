using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentController : ControllerBase
    {
        private readonly IncidentBL _incidentBL;

        // קבלת שכבת הלוגיקה העסקית
        public IncidentController(IncidentBL incidentBL)
        {
            _incidentBL = incidentBL;
        }

        // 1. שליפת כל התקלות
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncidentDTO>>> GetAll()
        {
            return await _incidentBL.GetAll();
        }

        // 2. שליפת תקלה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<IncidentDTO>> GetById(int id)
        {
            var incident = await _incidentBL.GetById(id);

            if (incident == null)
                return NotFound();

            return incident;
        }

        // 3. שליפת תקלות לפי סטטוס
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<IncidentDTO>>> GetByStatus(string status)
        {
            return await _incidentBL.GetByStatus(status);
        }

        // 4. שליפת תקלות לפי חומרה
        [HttpGet("severity/{severity}")]
        public async Task<ActionResult<IEnumerable<IncidentDTO>>> GetBySeverity(int severity)
        {
            return await _incidentBL.GetBySeverity(severity);
        }

        // 5. הוספת תקלה
        [HttpPost]
        public async Task<ActionResult<IncidentDTO>> Post(IncidentDTO dto)
        {
            string? error = await _incidentBL.Validate(dto);

            if (error != null)
                return BadRequest(error);

            var created = await _incidentBL.Add(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        // 6. עדכון תקלה
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IncidentDTO dto)
        {
            string? error = await _incidentBL.Validate(dto);

            if (error != null)
                return BadRequest(error);

            var updated = await _incidentBL.Update(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // 7. מחיקת תקלה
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