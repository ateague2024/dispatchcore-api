namespace DispatchCore.Api.Dtos
{
    public class CreateJobRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public string PickupAddress { get; set; } = string.Empty;
        public string DropoffAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}