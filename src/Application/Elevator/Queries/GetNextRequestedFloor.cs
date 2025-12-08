using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Application.Elevator.Queries;

public record GetNextRequestedFloorQuery : IRequest<FloorRequest?>
{
    public int ElevatorId { get; set; }
}

public class GetNextRequestedFloorQueryHandler : IRequestHandler<GetNextRequestedFloorQuery, FloorRequest?>
{
    private readonly IApplicationDbContext _context;

    public GetNextRequestedFloorQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FloorRequest?> Handle(GetNextRequestedFloorQuery request, CancellationToken cancellationToken)
    {
        return await _context.FloorRequests
            .Where(fr => fr.ElevatorCarId == request.ElevatorId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
