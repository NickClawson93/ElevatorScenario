using System;
using System.Collections.Generic;
using System.Text;
using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;

namespace ElevatorScenario.Application.Elevator.Commands;

public record RequestToFloorCommand : IRequest<List<FloorRequest>>
{
    public int ElevatorId { get; set; }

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
        _context.FloorRequests.Add(new FloorRequest
        {
            ElevatorCarId = request.ElevatorId,
            RequestedFloorId = new Random().Next(1, 100) // Simulate a random floor request between 1 and 100
        });
        return await _context.FloorRequests
            .Where(fr => fr.ElevatorCarId == request.ElevatorId)
            .ToListAsync(cancellationToken);
    }
}
