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

    public async Task TrySeedAsync()
    {
        // Seed elevators if none exist
        if (!_context.Elevators.Any())
        {
            var elevators = new[]
            {
                new ElevatorCar { Floor = 1 },
                new ElevatorCar { Floor = 5 }
            };

            await _context.Elevators.AddRangeAsync(elevators);
        }

        // Seed a few floor requests if none exist
        if (!_context.FloorRequests.Any())
        {
            var requests = new[]
            {
                new FloorRequest { ElevatorId = 1, RequestedFloor = 3 },
                new FloorRequest { ElevatorId = 2, RequestedFloor = 1 }
            };

            await _context.FloorRequests.AddRangeAsync(requests);
        }

        await _context.SaveChangesAsync();
    }
}
