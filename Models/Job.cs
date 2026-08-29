using System;

namespace DispatchCore.Api.Models
{
    public class Job
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string ServiceType { get; set; } = string.Empty;

        public string PickupAddress { get; set; } = string.Empty;

        public string DropoffAddress { get; set; } = string.Empty;

        public JobStatus Status { get; set; } = JobStatus.Pending;

        public int? AssignedDriverId { get; set; }
        public Driver? AssignedDriver { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AssignedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}