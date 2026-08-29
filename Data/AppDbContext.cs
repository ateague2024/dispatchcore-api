using DispatchCore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DispatchCore.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies => Set<Company>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Driver> Drivers => Set<Driver>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobStatusHistory> JobStatusHistories => Set<JobStatusHistory>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    }
}