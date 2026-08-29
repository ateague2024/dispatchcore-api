using DispatchCore.Api.Data;
using DispatchCore.Api.Dtos;
using DispatchCore.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DispatchCore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public JobsController(AppDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Dispatcher,Admin")]
        [HttpPost]
        public IActionResult CreateJob(CreateJobRequest request)
        {
            var companyId = int.Parse(User.FindFirst("companyId")!.Value);

            var job = new Job
            {
                CompanyId = companyId,
                CustomerName = request.CustomerName,
                ServiceType = request.ServiceType,
                PickupAddress = request.PickupAddress,
                DropoffAddress = request.DropoffAddress,
                Notes = request.Notes,
                Status = JobStatus.Pending
            };

            _db.Jobs.Add(job);
            _db.SaveChanges();

            return Ok(job);
        }

        [Authorize(Roles = "Dispatcher,Admin")]
        [HttpPut("{id}/assign")]
        public IActionResult AssignJob(int id, AssignJobRequest request)
        {
            var companyId = int.Parse(User.FindFirst("companyId")!.Value);

            var job = _db.Jobs.FirstOrDefault(j => j.Id == id && j.CompanyId == companyId);

            if (job == null)
                return NotFound("Job not found");

            var driver = _db.Drivers.FirstOrDefault(d => d.Id == request.DriverId && d.CompanyId == companyId);

            if (driver == null)
                return BadRequest("Invalid driver");

            job.AssignedDriverId = driver.Id;
            job.Status = JobStatus.Assigned;
            job.AssignedAt = DateTime.UtcNow;

            _db.SaveChanges();

            return Ok(job);
        }

        [Authorize(Roles = "Driver")]
        [HttpGet("my")]
        public IActionResult GetMyJobs()
        {
            var driverIdClaim = User.FindFirst("driverId");

            if (driverIdClaim == null)
                return Unauthorized("Driver not found in token");

            var driverId = int.Parse(driverIdClaim.Value);

            var jobs = _db.Jobs
                .Where(j => j.AssignedDriverId == driverId)
                .ToList();

            return Ok(jobs);
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("{id}/status")]
        public IActionResult UpdateMyJobStatus(int id, UpdateJobStatusRequest request)
        {
            var driverIdClaim = User.FindFirst("driverId");

            if (driverIdClaim == null)
                return Unauthorized("Driver not found in token");

            var driverId = int.Parse(driverIdClaim.Value);

            var job = _db.Jobs.FirstOrDefault(j => j.Id == id && j.AssignedDriverId == driverId);

            if (job == null)
                return NotFound("Job not found or not assigned to this driver");

            var oldStatus = job.Status;

            var isValidTransition =
                (oldStatus == JobStatus.Assigned && request.NewStatus == JobStatus.EnRoute) ||
                (oldStatus == JobStatus.EnRoute && request.NewStatus == JobStatus.OnSite) ||
                (oldStatus == JobStatus.OnSite && request.NewStatus == JobStatus.Completed);

            if (!isValidTransition)
                return BadRequest($"Invalid status transition from {oldStatus} to {request.NewStatus}");

            job.Status = request.NewStatus;

            if (request.NewStatus == JobStatus.Completed)
            {
                job.CompletedAt = DateTime.UtcNow;
            }

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            var history = new JobStatusHistory
            {
                JobId = job.Id,
                OldStatus = oldStatus,
                NewStatus = request.NewStatus,
                ChangedByUserId = userId,
                ChangedAt = DateTime.UtcNow,
                Notes = request.Notes
            };

            _db.JobStatusHistories.Add(history);
            _db.SaveChanges();

            return Ok(job);
        }
    }

}
