using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Résultat d'une tentative de quiz / examen par un apprenant.
    public class Tentative
    {
        public int Id { get; set; }

        public int ApprenantId { get; set; }

        [JsonIgnore]
        public Apprenant? Apprenant { get; set; }

        public int ModaliteId { get; set; }

        [JsonIgnore]
        public Modalite? Modalite { get; set; }

        // Nombre de bonnes réponses et nombre total de questions.
        public int Score { get; set; }
        public int Total { get; set; }

        public DateTime DateSoumission { get; set; } = DateTime.UtcNow;
    }
}
