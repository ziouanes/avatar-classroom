using g2soir2026.Infra;
using g2soir2026.Models;
using g2soir2026.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace g2soir2026.Controllers
{
    // ModaliteId est optionnel : s'il est fourni, l'avatar enseigne cette modalité (Cours) ;
    // sinon on retombe sur le support de cours de la formation.
    // AvatarKey choisit l'avatar (persona visuelle + voix) ; défaut = premier preset.
    public record StartLessonRequest(int FormationId, string? StudentName, int? ModaliteId = null, string? AvatarKey = null);

    // Un avatar sélectionnable : identité visuelle Anam + voix. Toutes les combinaisons ci-dessous
    // ont été validées contre l'API session-token.
    public record AvatarPreset(string Key, string Name, string AvatarId, string AvatarModel, string VoiceId);

    [ApiController]
    [Route("api/[controller]")]
    public class AnamController : ControllerBase
    {
        // Catalogue d'avatars proposés à l'apprenant.
        private static readonly List<AvatarPreset> Avatars = new()
        {
            new("mia",     "Mia",     "edf6fdcb-acab-44b8-b974-ded72665ee26", "cara-3", "de23e340-1416-4dd8-977d-065a7ca11697"),
            new("anne",    "Anne",    "27e12daa-50fc-4384-93c2-ebca73f1f78d", "cara-3", "90a1acd3-4fc0-11f1-84b0-52bacf74fa75"),
            new("gabriel", "Gabriel", "6cc28442-cccd-42a8-b6e4-24b7210a09c5", "cara-4", "91a47e5a-4fc0-11f1-84b0-52bacf74fa75"),
            new("finn",    "Finn",    "8a339c9f-0666-46bd-ab27-e90acd0409dc", "cara-3", "90c1fb05-4fc0-11f1-84b0-52bacf74fa75"),
        };

        private readonly IServices<Formation> _formations;
        private readonly IServices<AiSession> _aiSessions;
        private readonly MyContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public AnamController(
            IServices<Formation> formations,
            IServices<AiSession> aiSessions,
            MyContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration config)
        {
            _formations = formations;
            _aiSessions = aiSessions;
            _context = context;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        // Liste des avatars disponibles pour le sélecteur côté client.
        [HttpGet("avatars")]
        public IActionResult GetAvatars() =>
            Ok(Avatars.Select(a => new { key = a.Key, name = a.Name }));

        [HttpPost("session-token")]
        public async Task<IActionResult> CreateSessionToken(StartLessonRequest request)
        {
            var apiKey = _config["Anam:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return StatusCode(503, new { error = "La clé API Anam n'est pas configurée. Définissez « Anam:ApiKey » via les user-secrets." });

            var formation = await _formations.GetById(request.FormationId);
            if (formation == null)
                return NotFound(new { error = "Formation introuvable." });

            // Cap dur sur la durée -> plafonne le nombre de tours de conversation (donc les tokens).
            var maxSessionSeconds = _config.GetValue<int?>("Anam:MaxSessionSeconds") ?? 180;

            // Le titre/le support à enseigner : soit une modalité (Cours) précise, soit la formation.
            var courseTitle = formation.Titre;
            var courseTopic = formation.Description ?? string.Empty;
            var courseMaterial = formation.Contenu ?? string.Empty;

            if (request.ModaliteId is int modaliteId)
            {
                var modalite = await _context.Modalites
                    .Include(md => md.Module)
                    .FirstOrDefaultAsync(md => md.Id == modaliteId);
                if (modalite == null)
                    return NotFound(new { error = "Activité introuvable." });

                courseTitle = modalite.Titre;
                courseTopic = modalite.Module?.Titre ?? formation.Titre;
                courseMaterial = modalite.Contenu ?? string.Empty;
            }

            // Prompt renvoyé au LLM à CHAQUE tour -> on reste bref pour limiter les tokens.
            // Le support de cours (Contenu) est tronqué : plus il est long, plus ça coûte de tokens/tour.
            var topic = courseTopic;
            if (topic.Length > 200)
                topic = topic.Substring(0, 200);

            var material = courseMaterial.Trim();
            if (material.Length > 1500)
                material = material.Substring(0, 1500);

            // Avatar choisi par l'apprenant (défaut = premier preset).
            var avatar = Avatars.FirstOrDefault(a => a.Key == request.AvatarKey) ?? Avatars[0];

            var systemPrompt =
                $"Tu es {avatar.Name}, un tuteur qui enseigne en français le cours « {courseTitle} ». " +
                $"Sujet : {topic} " +
                (material.Length > 0
                    ? $"Enseigne strictement à partir de ce support et n'invente rien au-delà :\n---\n{material}\n---\n"
                    : "") +
                "Explique pas à pas. Réponds toujours en français, en 2 phrases courtes maximum. " +
                "Ne pose pas de questions sauf si l'apprenant t'en pose une.";

            var payload = new
            {
                personaConfig = new
                {
                    name = avatar.Name,
                    avatarModel = avatar.AvatarModel,
                    llmId = "7736a22f-2d79-4720-952c-25fdca55ad40",   // GPT-4o-mini (le moins cher)
                    voiceId = avatar.VoiceId,
                    avatarId = avatar.AvatarId,
                    systemPrompt,
                    maxSessionLengthSeconds = maxSessionSeconds
                }
            };

            var client = _httpClientFactory.CreateClient();
            using var msg = new HttpRequestMessage(HttpMethod.Post, "https://api.anam.ai/v1/auth/session-token");
            msg.Headers.Add("Authorization", $"Bearer {apiKey}");
            msg.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await client.SendAsync(msg);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, new { error = "Anam API error", detail = body });

            var sessionToken = JsonDocument.Parse(body).RootElement.GetProperty("sessionToken").GetString();

            await _aiSessions.Create(new AiSession
            {
                FormationId = formation.Id,
                StudentName = string.IsNullOrWhiteSpace(request.StudentName) ? null : request.StudentName,
                StartedAt = DateTime.UtcNow
            });

            return Ok(new { sessionToken });
        }
    }
}
