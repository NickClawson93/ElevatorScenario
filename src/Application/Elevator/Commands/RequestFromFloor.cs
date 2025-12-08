using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Application.Elevator.Commands;

public record RequestFromFloorCommand : IRequest<List<FloorRequest>>
{
    public int Level { get; set; }
}

public class RequestFromFloorCommandHandler : IRequestHandler<RequestFromFloorCommand, List<FloorRequest>>
{
    private readonly IApplicationDbContext _context;

    public RequestFromFloorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    // *NTC returns the requested floor requests for the selected elevator car after adding the new request
    public async Task<List<FloorRequest>> Handle(RequestFromFloorCommand request, CancellationToken cancellationToken)
    {
        var floor = await _context.Floors
            .FirstOrDefaultAsync(f => f.Level == request.Level, cancellationToken);
        if (floor == null)
        {
            throw new Exception($"Floor with level {request.Level} does not exist.");
        }

        // *NTC gets the closest elevator car. obviously not an ideal 'algorithm', but better than nothing
        ElevatorCar? elevatorCar = await _context.Elevators
            .Include(ec => ec.Floor)
            .OrderBy(ec => Math.Abs(ec.Floor.Level - request.Level))
            .FirstOrDefaultAsync(cancellationToken);
        
        if (elevatorCar == null)
        {
            throw new Exception($"No closest elevator was found. Check if elevators exist in database");
        }
        _context.FloorRequests.Add(new FloorRequest
        {
            ElevatorCarId = elevatorCar.Id,
            RequestedFloorId = floor.Id,
        });
        await _context.SaveChangesAsync();
        return await _context.FloorRequests
            .Where(fr => fr.ElevatorCarId == elevatorCar.Id)
            .ToListAsync(cancellationToken);
    }
}
