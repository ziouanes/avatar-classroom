using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace g2soir2026.Pages
{
    public class ManageModel : PageModel
    {
        private readonly IServices<Formation> _formations;
        private readonly IServices<Categorie> _categories;

        public ManageModel(IServices<Formation> formations, IServices<Categorie> categories)
        {
            _formations = formations;
            _categories = categories;
        }

        [BindProperty]
        public Formation Input { get; set; } = new();

        // Fichier .md optionnel : son texte devient le support de cours (Contenu).
        [BindProperty]
        public IFormFile? MaterialFile { get; set; }

        private static readonly string[] AllowedExtensions = { ".md", ".markdown", ".txt" };

        public List<Formation> Formations { get; private set; } = new();
        public List<SelectListItem> CategoryOptions { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        private async Task LoadAsync()
        {
            Formations = await _formations.GetAll();
            var cats = await _categories.GetAll();
            CategoryOptions = cats
                .Select(c => new SelectListItem(c.Nom, c.Id.ToString()))
                .ToList();
        }

        public async Task OnGetAsync() => await LoadAsync();

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (string.IsNullOrWhiteSpace(Input.Titre))
                ModelState.AddModelError("Input.Titre", "A title is required.");

            // Un fichier .md importé remplace le support de cours saisi à la main.
            if (MaterialFile is { Length: > 0 })
            {
                var ext = Path.GetExtension(MaterialFile.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("MaterialFile", "Upload a .md, .markdown or .txt file.");
                }
                else if (MaterialFile.Length > 200_000)
                {
                    ModelState.AddModelError("MaterialFile", "File is too large (max 200 KB).");
                }
                else
                {
                    using var reader = new StreamReader(MaterialFile.OpenReadStream());
                    Input.Contenu = (await reader.ReadToEndAsync()).Trim();
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync();
                return Page();
            }

            var created = await _formations.Create(Input);
            Flash = $"Course \"{created.Titre}\" added.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _formations.Delete(id);
            Flash = "Course removed.";
            return RedirectToPage();
        }
    }
}
