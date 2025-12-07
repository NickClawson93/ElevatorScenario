using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElevatorScenario.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<ElevatorCar> Elevators => Set<ElevatorCar>();
    public DbSet<FloorRequest> FloorRequests => Set<FloorRequest>();
    public DbSet<Floor> Floors => Set<Floor>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
