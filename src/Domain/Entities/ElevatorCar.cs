using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorScenario.Domain.Entities;

public class ElevatorCar
{
    public int Id { get; set; }

    // *NTC Foreign key to Floor
    public int FloorId { get; set; }

    // *NTC Navigation property required for Include(ec => ec.Floor). Automatically populated by EF Core via FloorId foreign key
    public required Floor Floor { get; set; }

    public ICollection<FloorRequest> FloorRequests { get; set; } = new List<FloorRequest>();
}
