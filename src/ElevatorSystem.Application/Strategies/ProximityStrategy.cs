using System;
using System.Collections.Generic;
using System.Linq;
using ElevatorSystem.Core.Domain;

namespace ElevatorSystem.Application.Strategies
{
    public class ProximityStrategy : IDispatchStrategy
    {
        public IElevator SelectBestElevator(int targetFloor, IEnumerable<IElevator> elevators)
        {
            return elevators
                .OrderBy(e => CalculateCost(e, targetFloor))
                .First();
        }

        private int CalculateCost(IElevator elevator, int targetFloor)
        {
            int distance = Math.Abs(elevator.CurrentFloor - targetFloor);

            if (elevator.State == ElevatorState.Idle) return distance;

            // Optimistic: Moving towards target
            if ((elevator.CurrentDirection == Direction.Up && targetFloor >= elevator.CurrentFloor) ||
                (elevator.CurrentDirection == Direction.Down && targetFloor <= elevator.CurrentFloor))
            {
                return distance;
            }

            // Penalty: Moving away
            return distance + 20;
        }
    }
}