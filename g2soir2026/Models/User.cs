namespace g2soir2026.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        // Rôle applicatif : USER, ADMIN, ...
        public string Role { get; set; } = "USER";
    }
}
