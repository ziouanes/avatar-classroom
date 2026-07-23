using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Module = g2soir2026.Models.Module;

namespace g2soir2026.Pages.Admin
{
    public class ModalitesModel : PageModel
    {
        private readonly MyContext _context;

        public ModalitesModel(MyContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int ModuleId { get; set; }

        [BindProperty]
        public Modalite Input { get; set; } = new();

        public Module? Module { get; private set; }
        public List<Modalite> Modalites { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Module = await _context.Modules.FindAsync(ModuleId);
            Modalites = await _context.Modalites
                .Where(md => md.ModuleId == ModuleId)
                .OrderBy(md => md.Ordre)
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Module == null ? RedirectToPage("/Manage") : Page();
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

            Input.ModuleId = ModuleId;
            if (Input.Id > 0)
            {
                var existing = await _context.Modalites.FindAsync(Input.Id);
                if (existing != null)
                {
                    existing.Titre = Input.Titre;
                    existing.Type = Input.Type;
                    existing.Contenu = Input.Contenu;
                    existing.ReponseReference = Input.ReponseReference;
                    existing.Ordre = Input.Ordre;
                    await _context.SaveChangesAsync();
                    Flash = "Modalité updated.";
                }
            }
            else
            {
                _context.Modalites.Add(Input);
                await _context.SaveChangesAsync();
                Flash = "Modalité added.";
            }

            return RedirectToPage(new { moduleId = ModuleId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var modalite = await _context.Modalites.FindAsync(id);
            if (modalite != null)
            {
                _context.Modalites.Remove(modalite);
                await _context.SaveChangesAsync();
                Flash = "Modalité removed.";
            }
            return RedirectToPage(new { moduleId = ModuleId });
        }
    }
}
