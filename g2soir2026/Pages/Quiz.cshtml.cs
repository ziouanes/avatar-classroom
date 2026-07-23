using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace g2soir2026.Pages
{
    public class QuizModel : PageModel
    {
        private readonly MyContext _context;

        public QuizModel(MyContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int ModaliteId { get; set; }

        // Réponses : questionId -> choixId sélectionné.
        [BindProperty]
        public Dictionary<int, int> Answers { get; set; } = new();

        public Modalite? Modalite { get; private set; }
        public List<Question> Questions { get; private set; } = new();
        public int FormationId { get; private set; }

        public bool Submitted { get; private set; }
        public int Score { get; private set; }
        public int Total { get; private set; }
        public bool Saved { get; private set; }

        private async Task LoadAsync()
        {
            Modalite = await _context.Modalites.FindAsync(ModaliteId);
            if (Modalite == null) return;

            Questions = await _context.Questions
                .Include(q => q.Choix)
                .Where(q => q.ModaliteId == ModaliteId)
                .OrderBy(q => q.Ordre)
                .ToListAsync();

            var module = await _context.Modules.FindAsync(Modalite.ModuleId);
            FormationId = module?.FormationId ?? 0;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Modalite == null ? RedirectToPage("/Index") : Page();
        }

        public async Task<IActionResult> OnPostSubmitAsync()
        {
            await LoadAsync();
            if (Modalite == null)
                return RedirectToPage("/Index");

            Total = Questions.Count;
            Score = 0;
            foreach (var q in Questions)
            {
                if (Answers.TryGetValue(q.Id, out var choixId))
                {
                    var chosen = q.Choix.FirstOrDefault(c => c.Id == choixId);
                    if (chosen != null && chosen.EstCorrecte)
                        Score++;
                }
            }

            Submitted = true;

            // Enregistre la tentative si un apprenant est identifié (cookie posé à l'inscription).
            if (Request.Cookies.TryGetValue("apprenantId", out var raw) && int.TryParse(raw, out var apprenantId))
            {
                var apprenantExists = await _context.Apprenants.AnyAsync(a => a.Id == apprenantId);
                if (apprenantExists)
                {
                    _context.Tentatives.Add(new Tentative
                    {
                        ApprenantId = apprenantId,
                        ModaliteId = ModaliteId,
                        Score = Score,
                        Total = Total,
                        DateSoumission = DateTime.UtcNow
                    });
                    await _context.SaveChangesAsync();
                    Saved = true;
                }
            }

            return Page();
        }
    }
}
