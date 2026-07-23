using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Un module regroupe plusieurs modalités au sein d'une formation.
    public class Module
    {
        public int Id { get; set; }

        public string Titre { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Ordre d'affichage du module dans la formation.
        public int Ordre { get; set; }

        // Formation à laquelle appartient le module.
        public int FormationId { get; set; }

        [JsonIgnore]
        public Formation? Formation { get; set; }

        // Un module contient plusieurs modalités (cours, exercices, examens, quiz).
        [JsonIgnore]
        public ICollection<Modalite> Modalites { get; set; } = new List<Modalite>();
    }
}
