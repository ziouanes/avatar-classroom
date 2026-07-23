using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    public class Formation
    {
        public int Id { get; set; }

        public string Titre { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Le support de cours : ce que l'avatar doit enseigner à l'étudiant.
        public string? Contenu { get; set; }

        public decimal Prix { get; set; }

        public int DureeHeures { get; set; }

        // Catégorie à laquelle appartient la formation.
        public int? CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        // Une formation peut avoir plusieurs sessions.
        [JsonIgnore]
        public ICollection<Sessionf> Sessions { get; set; } = new List<Sessionf>();
    }
}
