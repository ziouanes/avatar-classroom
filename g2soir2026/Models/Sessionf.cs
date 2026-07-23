using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Sessionf = Session de Formation (créneau planifié d'une formation).
    public class Sessionf
    {
        public int Id { get; set; }

        public DateTime DateDebut { get; set; }

        public DateTime DateFin { get; set; }

        public string? Lieu { get; set; }

        public int NombrePlaces { get; set; }

        // Formation concernée par cette session.
        public int FormationId { get; set; }

        [JsonIgnore]
        public Formation? Formation { get; set; }
    }
}
