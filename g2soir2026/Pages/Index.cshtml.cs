using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace g2soir2026.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IServices<Formation> _formations;
        private readonly IServices<Categorie> _categories;

        public List<Formation> Formations { get; private set; } = new();
        public Dictionary<int, string> CategoryNames { get; private set; } = new();

        public IndexModel(IServices<Formation> formations, IServices<Categorie> categories)
        {
            _formations = formations;
            _categories = categories;
        }

        public async Task OnGetAsync()
        {
            Formations = await _formations.GetAll();
            var cats = await _categories.GetAll();
            CategoryNames = cats.ToDictionary(c => c.Id, c => c.Nom);
        }

        public string CategoryLabel(Formation f) =>
            f.CategorieId.HasValue && CategoryNames.TryGetValue(f.CategorieId.Value, out var name)
                ? name : "Course";
    }
}
