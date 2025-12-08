using ElevatorScenario.Application.Elevator.Commands;
using ElevatorScenario.Application.Elevator.Queries;
using ElevatorScenario.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ElevatorScenario.Web.Endpoints;

// *NTC Elevator related endpoints, called by the UI or other systems to interact with elevator operations
public class ElevatorController : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/{elevatorId}/requested-floors", GetRequestedFloors);
        groupBuilder.MapGet("/{elevatorId}/next-requested-floor", GetNextRequestedFloor);
        groupBuilder.MapPost("/request-to-floor", RequestToFloor);
        groupBuilder.MapPost("/request-from-floor", RequestFromFloor);
    }

    // *NTC starting point for adding new endpoints related to Elevator operations
    // Also, the endpoints return 200's for now, but that would be modified later once more developed
    public async Task<Ok<List<FloorRequest>>> GetRequestedFloors(ISender sender, int elevatorId)
    {
        var query = new GetRequestedFloorsQuery { ElevatorId = elevatorId };
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }
    public async Task<Ok<FloorRequest>> GetNextRequestedFloor(ISender sender, int elevatorId)
    {
        var query = new GetNextRequestedFloorQuery { ElevatorId = elevatorId };
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    public async Task<Ok<List<FloorRequest>>> RequestToFloor(ISender sender, int elevatorId, int level) // *NTC aka the 'push button in elevator' command, but didn't tie the name to the UI
    {
        var query = new RequestToFloorCommand { ElevatorId = elevatorId, Level = level };
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    public async Task<Ok<List<FloorRequest>>> RequestFromFloor(ISender sender, int level) // *NTC aka the 'call elevator' command, but I kept the name fairly generic because usage might vary
    {
        var query = new RequestFromFloorCommand { Level = level };
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }
}
