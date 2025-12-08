using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorScenario.Domain.Entities;

public class Floor
{
    public int Id { get; set; }
    public int Level { get; set; } // *NTC While we could just use Floor's Id to uniquely identify the 'level', it's a brittle option,
                                   // so I don't want to rely on FloorId as the way to expose which floor to choose
}
