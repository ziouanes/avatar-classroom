using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;

namespace g2soir2026.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModaliteController : ControllerBase
    {
        private readonly IServices<Modalite> _service;

        public ModaliteController(IServices<Modalite> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Modalite>>> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<Modalite>> GetById(int id)
        {
            var modalite = await _service.GetById(id);
            return modalite == null ? NotFound() : Ok(modalite);
        }

        [HttpPost]
        public async Task<ActionResult<Modalite>> Create(Modalite modalite)
        {
            var created = await _service.Create(modalite);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Modalite>> Update(int id, Modalite modalite)
        {
            modalite.Id = id;
            var updated = await _service.Update(id, modalite);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
