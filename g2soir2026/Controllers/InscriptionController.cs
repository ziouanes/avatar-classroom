using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;

namespace g2soir2026.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InscriptionController : ControllerBase
    {
        private readonly IServices<Inscription> _service;

        public InscriptionController(IServices<Inscription> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Inscription>>> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<Inscription>> GetById(int id)
        {
            var inscription = await _service.GetById(id);
            return inscription == null ? NotFound() : Ok(inscription);
        }

        [HttpPost]
        public async Task<ActionResult<Inscription>> Create(Inscription inscription)
        {
            var created = await _service.Create(inscription);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
