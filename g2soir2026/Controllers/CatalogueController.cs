using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;

namespace g2soir2026.Controllers
{
    // Expose le catalogue : les catégories et leurs formations.
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogueController : ControllerBase
    {
        private readonly IServices<Categorie> _service;

        public CatalogueController(IServices<Categorie> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Categorie>>> GetCatalogue()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categorie>> GetById(int id)
        {
            var categorie = await _service.GetById(id);
            return categorie == null ? NotFound() : Ok(categorie);
        }

        [HttpPost]
        public async Task<ActionResult<Categorie>> Create(Categorie categorie)
        {
            var created = await _service.Create(categorie);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Categorie>> Update(int id, Categorie categorie)
        {
            categorie.Id = id;
            var updated = await _service.Update(id, categorie);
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
