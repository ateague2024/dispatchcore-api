using System;

namespace DispatchCore.Api.Models
{
    public class JobStatusHistory
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job? Job { get; set; }

        public JobStatus OldStatus { get; set; }

        public JobStatus NewStatus { get; set; }

        public int ChangedByUserId { get; set; }
        public User? ChangedByUser { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public string Notes { get; set; } = string.Empty;
    }
}