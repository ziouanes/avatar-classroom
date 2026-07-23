using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;

namespace g2soir2026.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormationController : ControllerBase
    {
        private readonly IServices<Formation> _service;

        public FormationController(IServices<Formation> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Formation>>> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Formation>> GetById(int id)
        {
            var formation = await _service.GetById(id);
            return formation == null ? NotFound() : Ok(formation);
        }

        [HttpPost]
        public async Task<ActionResult<Formation>> Create(Formation formation)
        {
            var created = await _service.Create(formation);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Formation>> Update(int id, Formation formation)
        {
            formation.Id = id;
            var updated = await _service.Update(id, formation);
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
