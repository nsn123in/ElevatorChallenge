using Xunit;
using System.Collections.Generic;
using System.Linq;
using ElevatorSystem.Core;
using ElevatorSystem.Core.Domain;
using ElevatorSystem.Application.Strategies;
using ElevatorSystem.Application.Controllers;

namespace ElevatorSystem.Tests
{
    public class ElevatorTests
    {
        [Fact]
        public void Elevator_Should_Move_To_Requested_Floor()
        {
            // Arrange: Increase MovementTime to 2 so we can catch it in the "Moving" state
            var config = new SystemConfig { MovementTime = 2, TotalFloors = 10 };
            var elevator = new Elevator(1, config);

            // Act 1: Request Floor 2
            elevator.AddRequest(2);

            // Act 2: Tick once (1/2 seconds elapsed)
            elevator.Tick();

            // Assert 1: It should be mid-journey
            Assert.Equal(ElevatorState.Moving, elevator.State);
            Assert.Equal(1, elevator.CurrentFloor); // Still at floor 1

            // Act 3: Tick again (2/2 seconds elapsed)
            elevator.Tick();

            // Assert 2: Now it should have arrived
            Assert.Equal(2, elevator.CurrentFloor);
            Assert.Equal(ElevatorState.DoorsOpen, elevator.State); // It arrived and opened doors
        }

        [Fact]
        public void Elevator_Should_Wait_For_Passengers_Before_Moving_Again()
        {
            // Arrange: Elevator arrives at destination
            var config = new SystemConfig { DoorTime = 5 }; // Doors stay open 5 ticks
            var elevator = new Elevator(1, config);

            // Force arrival logic
            elevator.AddRequest(1);

            // Assert: Immediate Door Open
            Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

            // Act: Tick 4 times
            for (int i = 0; i < 4; i++) elevator.Tick();

            // Assert: Still open
            Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

            // Act: Tick 5th time (Time to close)
            elevator.Tick();

            // Assert: Closed and Idle
            Assert.Equal(ElevatorState.Idle, elevator.State);
        }

        [Fact]
        public void Strategy_Should_Select_Closest_Idle_Elevator()
        {
            // Arrange: 
            // Elevator 1 is at Floor 1 (Distance 9 from Floor 10)
            // Elevator 2 is at Floor 8 (Distance 2 from Floor 10)
            var config = new SystemConfig();
            var e1 = new Elevator(1, config);
            var e2 = new Elevator(2, config);

            // Move e2 to floor 8 manually for setup
            e2.AddRequest(8);
            for (int i = 0; i < 100; i++) e2.Tick(); // Ensure it arrives and goes Idle

            var strategy = new ProximityStrategy();
            var list = new List<IElevator> { e1, e2 };

            // Act: Request elevator for Floor 10
            var best = strategy.SelectBestElevator(10, list);

            // Assert: Should pick Elevator 2 (at floor 8) not Elevator 1 (at floor 1)
            Assert.Equal(2, best.Id);
        }

        [Fact]
        public void Elevator_Should_Not_YoYo()
        {
            // The "No Yo-Yo" Rule:
            // If elevator is at Floor 5 going UP to Floor 10, 
            // and a request comes for Floor 2,
            // it must finish going UP to 10 before going DOWN to 2.

            var config = new SystemConfig { MovementTime = 1 };
            var elevator = new Elevator(1, config);

            // 1. Send Elevator to Floor 5
            elevator.AddRequest(5);
            for (int i = 0; i < 10; i++) elevator.Tick(); // Arrived at 5

            // 2. Request Floor 10 (Set Direction UP)
            elevator.AddRequest(10);
            elevator.Tick(); // Starts moving UP

            // 3. Request Floor 1 (Request DOWN)
            elevator.AddRequest(1);

            // Act: Move 1 tick
            elevator.Tick();

            // Assert: Direction should still be UP, even though 1 is requested
            Assert.Equal(Direction.Up, elevator.CurrentDirection);
        }
    }
}