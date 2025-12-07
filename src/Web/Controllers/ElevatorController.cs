using ElevatorScenario.Application.Elevator.Queries;
using ElevatorScenario.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ElevatorScenario.Web.Endpoints;

public class ElevatorController : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/{elevatorId}/requested-floors", GetRequestedFloors);
    }

    public async Task<Ok<List<FloorRequest>>> GetRequestedFloors(ISender sender, int elevatorId)
    {
        var query = new GetRequestedFloorsQuery { ElevatorId = elevatorId };
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    //public async Task<Created<int>> CreateTodoItem(ISender sender, CreateTodoItemCommand command)
    //{
    //    var id = await sender.Send(command);

    //    return TypedResults.Created($"/{nameof(TodoItems)}/{id}", id);
    //}

    //public async Task<Results<NoContent, BadRequest>> UpdateTodoItem(ISender sender, int id, UpdateTodoItemCommand command)
    //{
    //    if (id != command.Id) return TypedResults.BadRequest();

    //    await sender.Send(command);

    //    return TypedResults.NoContent();
    //}

    //public async Task<Results<NoContent, BadRequest>> UpdateTodoItemDetail(ISender sender, int id, UpdateTodoItemDetailCommand command)
    //{
    //    if (id != command.Id) return TypedResults.BadRequest();

    //    await sender.Send(command);

    //    return TypedResults.NoContent();
    //}
}
