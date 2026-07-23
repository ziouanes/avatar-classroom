using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace g2soir2026.Pages.Admin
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

        [BindProperty]
        public string Enonce { get; set; } = string.Empty;

        // Jusqu'à 4 choix ; les vides sont ignorés.
        [BindProperty]
        public List<string?> Choix { get; set; } = new() { null, null, null, null };

        // Index (0..3) du choix correct.
        [BindProperty]
        public int CorrectIndex { get; set; }

        public Modalite? Modalite { get; private set; }
        public List<Question> Questions { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Modalite = await _context.Modalites.FindAsync(ModaliteId);
            Questions = await _context.Questions
                .Include(q => q.Choix)
                .Where(q => q.ModaliteId == ModaliteId)
                .OrderBy(q => q.Ordre)
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Modalite == null ? RedirectToPage("/Manage") : Page();
        }

        public async Task<IActionResult> OnPostAddQuestionAsync()
        {
            await LoadAsync();
            if (Modalite == null)
                return RedirectToPage("/Manage");

            var texts = Choix.Select(c => (c ?? string.Empty).Trim()).ToList();
            var filled = texts.Where(t => t.Length > 0).ToList();

            if (string.IsNullOrWhiteSpace(Enonce))
                ModelState.AddModelError(nameof(Enonce), "A question text is required.");
            if (filled.Count < 2)
                ModelState.AddModelError(nameof(Choix), "Provide at least 2 choices.");
            if (CorrectIndex < 0 || CorrectIndex >= texts.Count || texts[CorrectIndex].Length == 0)
                ModelState.AddModelError(nameof(CorrectIndex), "Mark which choice is correct.");

            if (!ModelState.IsValid)
                return Page();

            var nextOrdre = Questions.Any() ? Questions.Max(q => q.Ordre) + 1 : 1;
            var question = new Question
            {
                Enonce = Enonce.Trim(),
                Ordre = nextOrdre,
                ModaliteId = ModaliteId
            };

            for (var i = 0; i < texts.Count; i++)
            {
                if (texts[i].Length == 0) continue;
                question.Choix.Add(new Choix
                {
                    Texte = texts[i],
                    EstCorrecte = i == CorrectIndex
                });
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            Flash = "Question added.";
            return RedirectToPage(new { modaliteId = ModaliteId });
        }

        public async Task<IActionResult> OnPostDeleteQuestionAsync(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question != null)
            {
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();
                Flash = "Question removed.";
            }
            return RedirectToPage(new { modaliteId = ModaliteId });
        }
    }
}
