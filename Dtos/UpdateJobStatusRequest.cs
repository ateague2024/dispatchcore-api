using DispatchCore.Api.Models;

namespace DispatchCore.Api.Dtos
{
    public class UpdateJobStatusRequest
    {
        public JobStatus NewStatus { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}