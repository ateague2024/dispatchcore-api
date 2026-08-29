namespace DispatchCore.Api.Models
{
    public class Driver
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }
}