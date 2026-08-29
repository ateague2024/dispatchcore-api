using System;

namespace DispatchCore.Api.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string EntityType { get; set; } = string.Empty;
        // Example: "Job", "Driver", "User"

        public int EntityId { get; set; }

        public string Action { get; set; } = string.Empty;
        // Example: "Created", "Assigned", "StatusUpdated"

        public int PerformedByUserId { get; set; }
        public User? PerformedByUser { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public string Details { get; set; } = string.Empty;
    }
}