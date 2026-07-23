using g2soir2026.Infra;
using g2soir2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Module = g2soir2026.Models.Module;

namespace g2soir2026.Pages
{
    public class FormationDetailModel : PageModel
    {
        private readonly MyContext _context;

        public FormationDetailModel(MyContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int FormationId { get; set; }

        [BindProperty]
        public string Nom { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public Formation? Formation { get; private set; }
        public List<Module> Modules { get; private set; } = new();
        public Apprenant? CurrentApprenant { get; private set; }
        public bool IsEnrolled { get; private set; }

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Formation = await _context.Formations.FindAsync(FormationId);
            Modules = await _context.Modules
                .Where(m => m.FormationId == FormationId)
                .OrderBy(m => m.Ordre)
                .Include(m => m.Modalites.OrderBy(md => md.Ordre))
                .ToListAsync();

            if (Request.Cookies.TryGetValue("apprenantId", out var raw) && int.TryParse(raw, out var apprenantId))
            {
                CurrentApprenant = await _context.Apprenants.FindAsync(apprenantId);
                if (CurrentApprenant != null)
                {
                    IsEnrolled = await _context.Inscriptions
                        .AnyAsync(i => i.ApprenantId == apprenantId && i.FormationId == FormationId);
                }
            }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Formation == null ? RedirectToPage("/Index") : Page();
        }

        public async Task<IActionResult> OnPostEnrollAsync()
        {
            Formation = await _context.Formations.FindAsync(FormationId);
            if (Formation == null)
                return RedirectToPage("/Index");

            if (string.IsNullOrWhiteSpace(Nom) || string.IsNullOrWhiteSpace(Email))
            {
                Flash = "Please enter your name and email.";
                return RedirectToPage(new { formationId = FormationId });
            }

            var email = Email.Trim();
            var apprenant = await _context.Apprenants
                .FirstOrDefaultAsync(a => a.Email == email);
            if (apprenant == null)
            {
                apprenant = new Apprenant { Nom = Nom.Trim(), Email = email };
                _context.Apprenants.Add(apprenant);
                await _context.SaveChangesAsync();
            }

            var alreadyEnrolled = await _context.Inscriptions
                .AnyAsync(i => i.ApprenantId == apprenant.Id && i.FormationId == FormationId);
            if (!alreadyEnrolled)
            {
                _context.Inscriptions.Add(new Inscription
                {
                    ApprenantId = apprenant.Id,
                    FormationId = FormationId,
                    DateInscription = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            // Mémorise l'apprenant courant (pas d'authentification, simple cookie).
            Response.Cookies.Append("apprenantId", apprenant.Id.ToString(), new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });

            Flash = alreadyEnrolled ? "You're already enrolled — welcome back!" : "You're enrolled. Enjoy the course!";
            return RedirectToPage(new { formationId = FormationId });
        }
    }
}
