using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineerController : ControllerBase
    {
        private readonly EngineerBL _engineerBL;

        // קבלת שכבת הלוגיקה העסקית
        public EngineerController(EngineerBL engineerBL)
        {
            _engineerBL = engineerBL;
        }

        // שליפת כל המהנדסים
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EngineerDTO>>> GetAll()
        {
            return await _engineerBL.GetAll();
        }

        // שליפת מהנדס לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<EngineerDTO>> GetById(int id)
        {
            var engineer = await _engineerBL.GetById(id);

            if (engineer == null)
                return NotFound();

            return engineer;
        }

        // שליפת מהנדסים שנמצאים בכוננות
        [HttpGet("on-call")]
        public async Task<ActionResult<IEnumerable<EngineerDTO>>> GetOnCall()
        {
            return await _engineerBL.GetOnCall();
        }

        // הוספת מהנדס
        [HttpPost]
        public async Task<ActionResult<EngineerDTO>> Post(EngineerDTO dto)
        {
            if (!await _engineerBL.IsChannelValid(dto))
                return BadRequest("Notification channel not found.");

            if (await _engineerBL.IsEmailTaken(dto.Email))
                return Conflict("Email already exists.");

            var created = await _engineerBL.Add(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        // עדכון מהנדס
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, EngineerDTO dto)
        {
            if (!await _engineerBL.IsChannelValid(dto))
                return BadRequest("Notification channel not found.");

            if (await _engineerBL.IsEmailTaken(dto.Email, id))
                return Conflict("Email already exists.");

            var updated = await _engineerBL.Update(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // מחיקת מהנדס
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _engineerBL.IsInUse(id))
                return Conflict("Cannot delete an engineer connected to incidents or updates.");

            var deleted = await _engineerBL.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}