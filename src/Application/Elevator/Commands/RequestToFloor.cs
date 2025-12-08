using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Application.Elevator.Commands;

public record RequestToFloorCommand : IRequest<List<FloorRequest>>
{
    public int ElevatorId { get; set; }
    public int Level { get; set; } 
}

public class RequestToFloorCommandHandler : IRequestHandler<RequestToFloorCommand, List<FloorRequest>>
{
    private readonly IApplicationDbContext _context;

    public RequestToFloorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<FloorRequest>> Handle(RequestToFloorCommand request, CancellationToken cancellationToken)
    {
        var floor = await _context.Floors
            .FirstOrDefaultAsync(f => f.Level == request.Level, cancellationToken); // *NTC Database will enforce uniqueness of Levels in the Floors table, otherwise there would be bugs here
        if (floor == null)
        {
            throw new Exception($"Floor with level {request.Level} does not exist.");
        }

        // *NTC obviously not an ideal 'algorithm'. We'd eventually want to check if the floor is already requested before adding another request, but this is a good starting place
        _context.FloorRequests.Add(new FloorRequest
        {
            ElevatorCarId = request.ElevatorId,
            RequestedFloorId = floor.Id, 
        });
        await _context.SaveChangesAsync();
        return await _context.FloorRequests
            .Where(fr => fr.ElevatorCarId == request.ElevatorId)
            .ToListAsync(cancellationToken);
    }
}
