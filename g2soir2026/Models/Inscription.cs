using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Inscription d'un apprenant à une formation.
    public class Inscription
    {
        public int Id { get; set; }

        public int ApprenantId { get; set; }

        [JsonIgnore]
        public Apprenant? Apprenant { get; set; }

        public int FormationId { get; set; }

        [JsonIgnore]
        public Formation? Formation { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    }
}
