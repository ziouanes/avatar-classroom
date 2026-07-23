using System.Text.Json.Serialization;

namespace g2soir2026.Models
{
    // Type pédagogique d'une modalité.
    public enum ModaliteType
    {
        Cours,
        Exercice,
        Examen,
        Quiz
    }

    // Une modalité est une unité pédagogique d'un module.
    public class Modalite
    {
        public int Id { get; set; }

        public string Titre { get; set; } = string.Empty;

        public ModaliteType Type { get; set; } = ModaliteType.Cours;

        // Support pédagogique : texte du cours (Cours), énoncé (Exercice) ou intro (Quiz/Examen).
        public string? Contenu { get; set; }

        // Réponse de référence, utilisée pour les Exercices.
        public string? ReponseReference { get; set; }

        // Ordre d'affichage dans le module.
        public int Ordre { get; set; }

        // Module auquel appartient la modalité.
        public int ModuleId { get; set; }

        [JsonIgnore]
        public Module? Module { get; set; }

        // Questions du quiz / de l'examen.
        [JsonIgnore]
        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
