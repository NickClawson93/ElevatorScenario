using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ElevatorCar> Elevators { get; }
    DbSet<FloorRequest> FloorRequests { get; }
    DbSet<Floor> Floors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
