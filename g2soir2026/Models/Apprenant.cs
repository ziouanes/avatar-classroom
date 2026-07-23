using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Un apprenant inscrit à des formations. Pas de mot de passe (aucune authentification).
    public class Apprenant
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Inscriptions de l'apprenant aux formations.
        [JsonIgnore]
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
