using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Module = g2soir2026.Models.Module;

namespace g2soir2026.Pages.Admin
{
    public class ModulesModel : PageModel
    {
        private readonly MyContext _context;

        public ModulesModel(MyContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int FormationId { get; set; }

        [BindProperty]
        public Module Input { get; set; } = new();

        public Formation? Formation { get; private set; }
        public List<Module> Modules { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Formation = await _context.Formations.FindAsync(FormationId);
            Modules = await _context.Modules
                .Where(m => m.FormationId == FormationId)
                .OrderBy(m => m.Ordre)
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Formation == null ? RedirectToPage("/Manage") : Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Input.Titre))
                ModelState.AddModelError("Input.Titre", "A title is required.");

            if (!ModelState.IsValid)
            {
                await LoadAsync();
                return Page();
            }

            Input.FormationId = FormationId;
            if (Input.Id > 0)
            {
                var existing = await _context.Modules.FindAsync(Input.Id);
                if (existing != null)
                {
                    existing.Titre = Input.Titre;
                    existing.Description = Input.Description;
                    existing.Ordre = Input.Ordre;
                    await _context.SaveChangesAsync();
                    Flash = "Module updated.";
                }
            }
            else
            {
                _context.Modules.Add(Input);
                await _context.SaveChangesAsync();
                Flash = "Module added.";
            }

            return RedirectToPage(new { formationId = FormationId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module != null)
            {
                _context.Modules.Remove(module);
                await _context.SaveChangesAsync();
                Flash = "Module removed.";
            }
            return RedirectToPage(new { formationId = FormationId });
        }
    }
}
