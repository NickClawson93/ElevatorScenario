# ElevatorScenario

The project was generated using the [Clean.Architecture.Solution.Template](https://github.com/jasontaylordev/CleanArchitecture) version 10.0.0-preview. This is the architecture pattern I would choose for projects, large or small. Even though it's fairly hefty for a simple and straightforward set of requirements, it's the base that we would build the project off of. If multiple teams are depending on it, I would want it to be a recognizable pattern and a good foundation for building the rest of the project.

## Run

To run the web application:

Open a terminal in the /src/ClientApp directory

```
dotnet run
```

Navigate to the [swagger page](https://localhost:5001/api/index.html?url=/api/specification.json), which is a handy UI for making requests.

## Initial Data

Initial data is setup with 5 levels/floors, as well as 2 elevator cars, each with 1 starting request. The first elevator is on the 1st floor, and the second elevator is on the last (5th) floor.

Data will persist within the session (using an EF In Memory database), and will reset to initial data on a new session.

## Requirents -> APIs

### A person requests an elevator be sent to their current floor

/api/ElevatorController/request-from-floor

Parameters: level (int)

Expected behavior: Adds a request to the closest elevator. If level is between 1-3, then the request will be added to elevator 1, else added to elevator 2. If level is not in this range, then an error is thrown.

Returns: The list of requests for the elevator car that was found to be the closest, with the new one appended.

Response example:
```
[
  {
    "id": 1,
    "elevatorCarId": 1,
    "requestedFloorId": 3
  },
  {
    "id": 3,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  },
  {
    "id": 4,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  }
]
```

### A person requests that they be brought to a floor

/api/ElevatorController/request-to-floor

Parameters: elevatorId (int), level (int)

Expected behavior: Adds a request to the specified elevator. If level is not in this range, then an error is thrown.

Returns: The list of requests for the elevator car that was specified, with the new one appended.

Response example:
```
[
  {
    "id": 1,
    "elevatorCarId": 1,
    "requestedFloorId": 3
  },
  {
    "id": 3,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  },
  {
    "id": 4,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  }
]
```

### An elevator car requests all floors that it’s current passengers are servicing (e.g. to light up the buttons that show which floors the car is going to)

/api/ElevatorController/{elevatorId}/requested-floors

Parameters: elevatorId (int) in URL.

Expected behavior: No updates to data model.

Returns: The list of requests for the elevator car that was specified.

Response example:
```
[
  {
    "id": 1,
    "elevatorCarId": 1,
    "requestedFloorId": 3
  },
  {
    "id": 3,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  },
  {
    "id": 4,
    "elevatorCarId": 1,
    "requestedFloorId": 2
  }
]
```

### An elevator car requests the next floor it needs to service

/api/ElevatorController/{elevatorId}/next-requested-floor

Parameters: elevatorId (int) in URL.

Expected behavior: No updates to data model.

Returns: The first request for the elevator car that was specified.

Response example:
```
{
  "id": 1,
  "elevatorCarId": 1,
  "requestedFloorId": 3
}
```

## Tests

No unit tests to start, as we want to unblock other teams as soon as possible, but that would be the next step in this development.

## Next Steps

1. As mentioned, some base unit tests for the functions we have, so that future functions have a framework for adding unit tests
2. Connect to a real SQL database for persistence instead of the In Memory database
3. I like the idea of a PassTime function to pop off elevator requests
4. Improve the elevator algorithms

## Other Comments

1. If reviewing code, search for "*NTC" to find some of my comments on more interesting pieces
2. Since I used a template to set up the projects according to CLEAN architecture, there may be some artifacts of unused code. Try to ignore these! If I were to start again, I might either start from a different template or from scratch.
