using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace g2soir2026.Pages
{
    public class ExerciceModel : PageModel
    {
        private readonly MyContext _context;

        public ExerciceModel(MyContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int ModaliteId { get; set; }

        public Modalite? Modalite { get; private set; }
        public int FormationId { get; private set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Modalite = await _context.Modalites.FindAsync(ModaliteId);
            if (Modalite == null)
                return RedirectToPage("/Index");

            var module = await _context.Modules.FindAsync(Modalite.ModuleId);
            FormationId = module?.FormationId ?? 0;
            return Page();
        }
    }
}
