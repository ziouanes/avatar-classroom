using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Journalise une session de cours avec l'avatar IA (Anam).
    public class AiSession
    {
        public int Id { get; set; }

        public int FormationId { get; set; }

        [JsonIgnore]
        public Formation? Formation { get; set; }

        public string? StudentName { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    }
}
