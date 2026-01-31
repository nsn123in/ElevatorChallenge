using System.Collections.Generic;
using ElevatorSystem.Core.Domain;

namespace ElevatorSystem.Application.Strategies
{
    public interface IDispatchStrategy
    {
        IElevator SelectBestElevator(int targetFloor, IEnumerable<IElevator> elevators);
    }
}