using Microsoft.EntityFrameworkCore;
using InfraPulse.Api.Models;

namespace InfraPulse.Api.Data;

public class InfraPulseDbContext : DbContext
{
    public InfraPulseDbContext(
        DbContextOptions<InfraPulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<InfraPulse.Api.Models.Application> Applications
        => Set<InfraPulse.Api.Models.Application>();
}