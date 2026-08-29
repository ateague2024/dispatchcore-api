namespace DispatchCore.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
        // "Admin", "Dispatcher", "Driver"

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}