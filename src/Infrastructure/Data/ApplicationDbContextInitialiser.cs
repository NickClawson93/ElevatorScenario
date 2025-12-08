using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Infrastructure.Data;

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            // See https://jasontaylor.dev/ef-core-database-initialisation-strategies
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    // *NTC Simple seed data for testing purposes
    public async Task TrySeedAsync()
    {
        List<Floor> floors = new List<Floor>();
        List<ElevatorCar> elevators = new List<ElevatorCar>();
        List<FloorRequest> floorRequests = new List<FloorRequest>();

        floors.AddRange(new[]
        {
            new Floor { Id = 1, Level = 1 },
            new Floor { Id = 2, Level = 2 },
            new Floor { Id = 3, Level = 3 },
            new Floor { Id = 4, Level = 4 },
            new Floor { Id = 5, Level = 5 }
        });

        elevators.AddRange(new[]
        {
            new ElevatorCar { Id = 1, FloorId = floors.First().Id, Floor = floors.First() },
            new ElevatorCar { Id = 2, FloorId = floors.Last().Id, Floor = floors.Last() }
        });

        floorRequests.AddRange(new[]
        {
            new FloorRequest { Id = 1, ElevatorCarId = elevators.First().Id, RequestedFloorId = floors[2].Id },
            new FloorRequest { Id = 2, ElevatorCarId = elevators.Last().Id, RequestedFloorId = floors[0].Id }
        });

        await _context.Floors.AddRangeAsync(floors);
        await _context.Elevators.AddRangeAsync(elevators);
        await _context.FloorRequests.AddRangeAsync(floorRequests);

        await _context.SaveChangesAsync();
    }
}
