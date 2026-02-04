using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ElevatorSystem.Application.Controllers;
using ElevatorSystem.Application.Strategies;
using ElevatorSystem.Core;
using ElevatorSystem.Core.Domain;

namespace ElevatorSystem.ConsoleUI
{
    class Program
    {
        // Configuration
        const int TOTAL_FLOORS = 10;
        const int NUM_ELEVATORS = 4;
        const int MOVEMENT_DELAY = 10; // 10 ticks (1 tick = 1 second) to move 1 floor (10s per floor)
        // Demo speed: milliseconds per simulation tick (lower => faster demo)
        const int TICK_MS = 100; // was 1000

        static void Main(string[] args)
        {
            // 1. Setup
            var config = new SystemConfig
            {
                TotalFloors = TOTAL_FLOORS,
                MovementTime = MOVEMENT_DELAY,
                DoorTime = 10 // 10 seconds dwell time when doors are open
            };

            var strategy = new ProximityStrategy();
            var controller = new ElevatorController(NUM_ELEVATORS, config, strategy);

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("      ELEVATOR SYSTEM - AUTOMATED TEST RUN");
            Console.WriteLine("=================================================");
            Console.ResetColor();
            Console.WriteLine($"Building: {TOTAL_FLOORS} Floors. Elevators: {NUM_ELEVATORS}.\n");

            // Run scenarios that mirror unit tests, in slow mode

            // TEST 1: Elevator_Should_Move_To_Requested_Floor
            PrintHeader("TEST 1: Elevator_Should_Move_To_Requested_Floor");
            Console.WriteLine("Arrange: Car 1 at Floor 1, request Floor 2");
            controller.RequestElevator(2);
            // Run enough ticks to show moving state and arrival (MovementTime ticks)
            RunDashboardSimulation(controller, durationTicks: config.MovementTime + 2);

            Thread.Sleep(200);

            // TEST 2: Elevator_Should_Wait_For_Passengers_Before_Moving_Again
            PrintHeader("TEST 2: Elevator_Should_Wait_For_Passengers_Before_Moving_Again");
            Console.WriteLine("Arrange: Request current floor on an idle car to open doors and wait DoorTime");
            // Request floor where an idle elevator sits to open doors
            var idleElev = controller.GetElevators().First();
            controller.RequestElevator(idleElev.CurrentFloor);
            RunDashboardSimulation(controller, durationTicks: config.DoorTime + 2);

            Thread.Sleep(200);

            // TEST 3: Strategy_Should_Select_Closest_Idle_Elevator
            PrintHeader("TEST 3: Strategy_Should_Select_Closest_Idle_Elevator");
            Console.WriteLine("Arrange: Move Car 2 to Floor 8, then ask strategy for Floor 10");
            var elevators = controller.GetElevators().ToList();
            var car2 = elevators[1];
            car2.AddRequest(8);
            // Run enough ticks for car2 to move to 8
            RunDashboardSimulation(controller, durationTicks: (Math.Abs(car2.CurrentFloor - 8) + 1) * config.MovementTime);

            var selected = strategy.SelectBestElevator(10, controller.GetElevators());
            Console.WriteLine($"Strategy selected Car {selected.Id} for Floor 10 (expected nearest)");
            RunDashboardSimulation(controller, durationTicks: 3);

            Thread.Sleep(200);

            // TEST 4: Elevator_Should_Not_YoYo
            PrintHeader("TEST 4: Elevator_Should_Not_YoYo");
            Console.WriteLine("Arrange: Send Car 1 to Floor 5, then add requests 10 and 1 while moving up");
            var car1 = controller.GetElevators().First();
            car1.AddRequest(5);
            // Run until car1 reaches or starts moving
            RunDashboardSimulation(controller, durationTicks: (Math.Abs(car1.CurrentFloor - 5) + 1) * config.MovementTime);

            // Now request 10 and then 1
            car1.AddRequest(10);
            controller.RequestElevator(1);

            // Run a few ticks and observe direction remains UP while serving up requests
            RunDashboardSimulation(controller, durationTicks: 6);

            Console.WriteLine("\nAutomated test run complete.");
        }

        static void WaitForUser()
        {
            // Non-blocking brief pause so scenarios progress automatically in slow/demo mode
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n>> Automated run: brief pause <<");
            Console.ResetColor();
            Thread.Sleep(1000);
        }

        static void PrintHeader(string title)
        {
            // Print a visible header but do not clear the console so previous logs remain visible
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine();
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($" {title}");
            Console.WriteLine("-------------------------------------------------");
            Console.ResetColor();
        }

        static void RunDashboardSimulation(ElevatorController controller, int durationTicks)
        {
            // Prepare the console area
            Console.CursorVisible = false; // Hide blinking cursor
            // Keep appending logs so previous test output remains visible for reviewer
            int top = Console.CursorTop;   // Remember where we started for this run

            for (int i = 0; i < durationTicks; i++)
            {
                controller.Step();

                // Reset cursor to the top of our table every time (Draw over old text)
                Console.SetCursorPosition(0, top);

                Console.WriteLine($"Simulation Time: {i}/{durationTicks} ticks".PadRight(50));
                Console.WriteLine("| ID | Floor | State      | Dir  | Activity          |");
                Console.WriteLine("|----|-------|------------|------|-------------------|");

                foreach (var e in controller.GetElevators())
                {
                    string color = "\u001b[0m"; // Default
                    if (e.State == ElevatorState.Moving) color = "\u001b[32m"; // Green
                    else if (e.State == ElevatorState.DoorsOpen) color = "\u001b[33m"; // Yellow

                    string arrow = e.CurrentDirection == Direction.Up ? "UP" :
                                   e.CurrentDirection == Direction.Down ? "DOWN" : "--";

                    string visualState = e.State.ToString();
                    if (e.State == ElevatorState.Moving) visualState = "MOVING >>";
                    if (e.State == ElevatorState.DoorsOpen) visualState = "* OPEN *";

                    Console.WriteLine($"| {e.Id}  |  {e.CurrentFloor.ToString("00")}   | {color}{visualState,-10}\u001b[0m | {arrow,-4} |                   |");
                }

                // Speed of animation: simulation tick delay controlled by TICK_MS
                Thread.Sleep(TICK_MS);
            }

            Console.CursorVisible = true;
            Console.WriteLine(); // New line at end
        }
    }
}
