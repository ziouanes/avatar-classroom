using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace g2soir2026.Pages.Admin
{
    public class InscriptionsModel : PageModel
    {
        private readonly IServices<Inscription> _inscriptions;
        private readonly IServices<Apprenant> _apprenants;
        private readonly IServices<Formation> _formations;

        public InscriptionsModel(
            IServices<Inscription> inscriptions,
            IServices<Apprenant> apprenants,
            IServices<Formation> formations)
        {
            _inscriptions = inscriptions;
            _apprenants = apprenants;
            _formations = formations;
        }

        [BindProperty]
        public int ApprenantId { get; set; }

        [BindProperty]
        public int FormationId { get; set; }

        public List<Inscription> Inscriptions { get; private set; } = new();
        public List<SelectListItem> ApprenantOptions { get; private set; } = new();
        public List<SelectListItem> FormationOptions { get; private set; } = new();
        public Dictionary<int, string> ApprenantNames { get; private set; } = new();
        public Dictionary<int, string> FormationTitres { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Inscriptions = await _inscriptions.GetAll();
            var apprenants = await _apprenants.GetAll();
            var formations = await _formations.GetAll();

            ApprenantOptions = apprenants.Select(a => new SelectListItem($"{a.Nom} ({a.Email})", a.Id.ToString())).ToList();
            FormationOptions = formations.Select(f => new SelectListItem(f.Titre, f.Id.ToString())).ToList();
            ApprenantNames = apprenants.ToDictionary(a => a.Id, a => a.Nom);
            FormationTitres = formations.ToDictionary(f => f.Id, f => f.Titre);
        }

        public async Task OnGetAsync() => await LoadAsync();

        public async Task<IActionResult> OnPostEnrollAsync()
        {
            if (ApprenantId <= 0 || FormationId <= 0)
            {
                Flash = "Pick both a learner and a formation.";
                return RedirectToPage();
            }

            var existing = await _inscriptions.GetAll();
            if (existing.Any(i => i.ApprenantId == ApprenantId && i.FormationId == FormationId))
            {
                Flash = "That learner is already enrolled in this formation.";
                return RedirectToPage();
            }

            await _inscriptions.Create(new Inscription
            {
                ApprenantId = ApprenantId,
                FormationId = FormationId,
                DateInscription = DateTime.UtcNow
            });
            Flash = "Learner enrolled.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _inscriptions.Delete(id);
            Flash = "Enrollment removed.";
            return RedirectToPage();
        }
    }
}
