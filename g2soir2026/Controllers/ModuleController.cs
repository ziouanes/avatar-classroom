using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;
using Module = g2soir2026.Models.Module;

namespace g2soir2026.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModuleController : ControllerBase
    {
        private readonly IServices<Module> _service;

        public ModuleController(IServices<Module> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Module>>> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult<Module>> GetById(int id)
        {
            var module = await _service.GetById(id);
            return module == null ? NotFound() : Ok(module);
        }

        [HttpPost]
        public async Task<ActionResult<Module>> Create(Module module)
        {
            var created = await _service.Create(module);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Module>> Update(int id, Module module)
        {
            module.Id = id;
            var updated = await _service.Update(id, module);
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
