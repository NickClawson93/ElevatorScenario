using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ElevatorScenario.Application.Common.Interfaces;
using ElevatorScenario.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElevatorScenario.Application.Elevator.Queries;

public record GetRequestedFloorsQuery : IRequest<List<FloorRequest>>
{
    public int ElevatorId { get; set; }
}

public class GetRequestedFloorsQueryHandler : IRequestHandler<GetRequestedFloorsQuery, List<FloorRequest>>
{
    private readonly IApplicationDbContext _context;

    public GetRequestedFloorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<FloorRequest>> Handle(GetRequestedFloorsQuery request, CancellationToken cancellationToken)
    {
        return await _context.FloorRequests
            .Where(fr => fr.ElevatorCarId == request.ElevatorId)
            .ToListAsync(cancellationToken);
    }
}
