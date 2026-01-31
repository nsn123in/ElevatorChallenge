using System.Collections.Generic;
using ElevatorSystem.Core;
using ElevatorSystem.Core.Domain;
using ElevatorSystem.Application.Strategies;

namespace ElevatorSystem.Application.Controllers
{
    public class ElevatorController
    {
        private readonly List<IElevator> _elevators;
        private readonly IDispatchStrategy _strategy;

        public ElevatorController(int count, SystemConfig config, IDispatchStrategy strategy)
        {
            _strategy = strategy;
            _elevators = new List<IElevator>();
            for (int i = 1; i <= count; i++)
            {
                _elevators.Add(new Elevator(i, config));
            }
        }

        public void RequestElevator(int floor)
        {
            var elevator = _strategy.SelectBestElevator(floor, _elevators);
            elevator.AddRequest(floor);
        }

        public void Step()
        {
            foreach (var elevator in _elevators) elevator.Tick();
        }

        public IEnumerable<IElevator> GetElevators() => _elevators;
    }
}