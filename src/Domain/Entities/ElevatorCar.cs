using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorScenario.Domain.Entities;

public class ElevatorCar
{
    public int Id { get; set; }
    public int FloorId { get; set; }
    public ICollection<FloorRequest> FloorRequests { get; set; } = new List<FloorRequest>();
}
