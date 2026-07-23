using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Une question d'un quiz ou d'un examen.
    public class Question
    {
        public int Id { get; set; }

        public string Enonce { get; set; } = string.Empty;

        // Ordre d'affichage dans la modalité.
        public int Ordre { get; set; }

        // Modalité (Quiz/Examen) à laquelle appartient la question.
        public int ModaliteId { get; set; }

        [JsonIgnore]
        public Modalite? Modalite { get; set; }

        // Choix de réponse proposés (un seul est correct).
        [JsonIgnore]
        public ICollection<Choix> Choix { get; set; } = new List<Choix>();
    }
}
