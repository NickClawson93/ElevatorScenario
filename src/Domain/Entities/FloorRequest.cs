using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorScenario.Domain.Entities;

public class FloorRequest
{
    public int Id { get; set; }
    public int ElevatorCarId { get; set; }
    public int RequestedFloorId { get; set; }
}
