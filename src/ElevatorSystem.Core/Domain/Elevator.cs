using System;
using System.Linq;

namespace ElevatorSystem.Core.Domain
{
    public class Elevator : IElevator
    {
        private readonly SystemConfig _config;
        private readonly bool[] _stops;
        private int _actionTimer;

        public int Id { get; }
        public int CurrentFloor { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public ElevatorState State { get; private set; }

        public Elevator(int id, SystemConfig config)
        {
            Id = id;
            _config = config;
            CurrentFloor = 1;
            State = ElevatorState.Idle;
            CurrentDirection = Direction.Idle;
            _stops = new bool[_config.TotalFloors + 1];
        }

        public void AddRequest(int floor)
        {
            if (floor < 1 || floor > _config.TotalFloors) return;
            _stops[floor] = true;

            if (State == ElevatorState.Idle)
            {
                if (floor == CurrentFloor) OpenDoors();
                else
                {
                    CurrentDirection = floor > CurrentFloor ? Direction.Up : Direction.Down;
                    StartMoving();
                }
            }
        }

        public void Tick()
        {
            if (State == ElevatorState.Idle) return;

            _actionTimer--;
            if (_actionTimer <= 0)
            {
                if (State == ElevatorState.Moving) ArriveAtFloor();
                else if (State == ElevatorState.DoorsOpen) CloseDoors();
            }
        }

        private void StartMoving()
        {
            State = ElevatorState.Moving;
            _actionTimer = _config.MovementTime;
        }

        private void ArriveAtFloor()
        {
            CurrentFloor += (CurrentDirection == Direction.Up ? 1 : -1);

            if (_stops[CurrentFloor]) OpenDoors();
            else
            {
                if (HasRequestsInDirection(CurrentDirection)) StartMoving();
                else CheckNextMove();
            }
        }

        private void OpenDoors()
        {
            State = ElevatorState.DoorsOpen;
            _actionTimer = _config.DoorTime;
        }

        private void CloseDoors()
        {
            _stops[CurrentFloor] = false;
            CheckNextMove();
        }

        private void CheckNextMove()
        {
            if (HasRequestsInDirection(CurrentDirection)) StartMoving();
            else if (HasRequestsAnywhere())
            {
                CurrentDirection = CurrentDirection == Direction.Up ? Direction.Down : Direction.Up;
                StartMoving();
            }
            else
            {
                State = ElevatorState.Idle;
                CurrentDirection = Direction.Idle;
            }
        }

        private bool HasRequestsInDirection(Direction dir)
        {
            if (dir == Direction.Up) return _stops.Skip(CurrentFloor + 1).Any(x => x);
            if (dir == Direction.Down) return _stops.Take(CurrentFloor).Any(x => x);
            return false;
        }

        private bool HasRequestsAnywhere() => _stops.Any(x => x);

        public string GetStatus() => $"[Car {Id}] Floor: {CurrentFloor.ToString("00")} | {State.ToString().PadRight(10)} | {CurrentDirection.ToString().PadRight(4)}";
    }
}