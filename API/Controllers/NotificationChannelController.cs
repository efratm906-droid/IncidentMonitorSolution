using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationChannelController : ControllerBase
    {
        private readonly NotificationChannelBL _bl;

        public NotificationChannelController(NotificationChannelBL bl)
        {
            _bl = bl;
        }

        // שליפת הכול
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationChannelDTO>>> GetAll()
        {
            return await _bl.GetAll();
        }

        // שליפה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationChannelDTO>> GetById(int id)
        {
            var item = await _bl.GetById(id);

            if (item == null)
                return NotFound();

            return item;
        }

        // הוספה
        [HttpPost]
        public async Task<ActionResult<NotificationChannelDTO>> Post(NotificationChannelDTO dto)
        {
            if (await _bl.IsNameTaken(dto.Name))
                return Conflict("Notification channel name already exists.");

            var created = await _bl.Add(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // עדכון
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, NotificationChannelDTO dto)
        {
            if (await _bl.IsNameTaken(dto.Name, id))
                return Conflict("Notification channel name already exists.");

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