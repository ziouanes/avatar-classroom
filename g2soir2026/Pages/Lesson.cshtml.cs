using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace g2soir2026.Pages
{
    public class LessonModel : PageModel
    {
        private readonly IServices<Formation> _formations;

        [BindProperty(SupportsGet = true)]
        public int FormationId { get; set; }

        // Modalité (Cours) optionnelle : l'avatar enseigne alors ce contenu précis.
        [BindProperty(SupportsGet = true)]
        public int? ModaliteId { get; set; }

        public Formation? Formation { get; private set; }

        public LessonModel(IServices<Formation> formations)
        {
            _formations = formations;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Formation = await _formations.GetById(FormationId);
            return Formation == null ? RedirectToPage("/Index") : Page();
        }
    }
}
