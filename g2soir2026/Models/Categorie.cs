using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Une catégorie regroupe plusieurs formations.
        [JsonIgnore]
        public ICollection<Formation> Formations { get; set; } = new List<Formation>();
    }
}
