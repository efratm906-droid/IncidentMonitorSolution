using BL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly ServiceBL _bl;

        public ServiceController(ServiceBL bl)
        {
            _bl = bl;
        }

        // שליפת הכול
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceDTO>>> GetAll()
        {
            return await _bl.GetAll();
        }

        // שליפה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceDTO>> GetById(int id)
        {
            var item = await _bl.GetById(id);

            if (item == null)
                return NotFound();

            return item;
        }

        // הוספה
        [HttpPost]
        public async Task<ActionResult<ServiceDTO>> Post(ServiceDTO dto)
        {
            var created = await _bl.Add(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // עדכון
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ServiceDTO dto)
        {
            if (!await _bl.Update(id, dto))
                return NotFound();

            return NoContent();
        }

        // מחיקה
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _bl.HasIncidents(id))
                return Conflict("Cannot delete a service that has incidents.");

            if (!await _bl.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}