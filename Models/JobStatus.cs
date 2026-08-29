namespace DispatchCore.Api.Models
{
    public enum JobStatus
    {
        Pending = 0,
        Assigned = 1,
        EnRoute = 2,
        OnSite = 3,
        Completed = 4,
        Cancelled = 5
    }
}