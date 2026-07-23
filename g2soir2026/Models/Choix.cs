using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Un choix de réponse à une question. Un seul choix par question est correct.
    public class Choix
    {
        public int Id { get; set; }

        public string Texte { get; set; } = string.Empty;

        public bool EstCorrecte { get; set; }

        // Question à laquelle appartient le choix.
        public int QuestionId { get; set; }

        [JsonIgnore]
        public Question? Question { get; set; }
    }
}
