using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;

namespace g2soir2026.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprenantController : ControllerBase
    {
        private readonly IServices<Apprenant> _service;

        public ApprenantController(IServices<Apprenant> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Apprenant>>> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<Apprenant>> GetById(int id)
        {
            var apprenant = await _service.GetById(id);
            return apprenant == null ? NotFound() : Ok(apprenant);
        }

        [HttpPost]
        public async Task<ActionResult<Apprenant>> Create(Apprenant apprenant)
        {
            var created = await _service.Create(apprenant);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Apprenant>> Update(int id, Apprenant apprenant)
        {
            apprenant.Id = id;
            var updated = await _service.Update(id, apprenant);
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
