using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ElevatorSystem.Core;
using ElevatorSystem.Core.Domain;
using ElevatorSystem.Application.Controllers;
using ElevatorSystem.Application.Strategies;

namespace ElevatorSystem.ConsoleUI
{
    class Program
    {
        // Configuration
        const int TOTAL_FLOORS = 10;
        const int NUM_ELEVATORS = 4;
        const int MOVEMENT_DELAY = 10; // 10 ticks (1 tick = 1 second) to move 1 floor (10s per floor)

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

            // 2. Intro
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("      ELEVATOR SYSTEM - INTERACTIVE DEMO");
            Console.WriteLine("=================================================");
            Console.ResetColor();
            Console.WriteLine($"Building: {TOTAL_FLOORS} Floors. Elevators: {NUM_ELEVATORS}.");
            Console.WriteLine("Visual Mode: Dashboard (Updates in-place).");
            Console.WriteLine("\n[Press ENTER to Begin]");
            Console.ReadLine();

            // =========================================================
            // SCENARIO 1
            // =========================================================
            PrintHeader("SCENARIO 1: Basic Pickup");
            Console.WriteLine("Context:  All elevators are IDLE at Floor 1.");
            Console.WriteLine("Action:   User at Floor 6 presses 'UP'.");
            Console.WriteLine("Expected: Car 1 (closest available) should move to Floor 6.");

            WaitForUser(); // <--- GIVES TIME TO READ

            Console.WriteLine("Sending Request for Floor 6...");
            controller.RequestElevator(6);

            // Run simulation for 80 ticks (enough to arrive)
            RunDashboardSimulation(controller, durationTicks: 80);


            // =========================================================
            // SCENARIO 2
            // =========================================================
            PrintHeader("SCENARIO 2: Smart Proximity Logic");
            Console.WriteLine("Context:  Car 1 is now at Floor 6. Cars 2-4 are at Floor 1.");
            Console.WriteLine("Action:   User at Floor 5 presses 'DOWN'.");
            Console.WriteLine("Expected: System should pick Car 1 (Distance 1) instead of Car 2 (Distance 4).");

            WaitForUser(); // <--- GIVES TIME TO READ

            Console.WriteLine("Sending Request for Floor 5...");
            controller.RequestElevator(5);

            RunDashboardSimulation(controller, durationTicks: 60);

            // =========================================================
            // SCENARIO 3
            // =========================================================
            PrintHeader("SCENARIO 3: The 'No Yo-Yo' Rule");
            Console.WriteLine("Context:  We manually force Car 3 to go to Floor 10.");
            Console.WriteLine("Action:   While Car 3 is moving UP, we request Floor 2.");
            Console.WriteLine("Expected: Car 3 must NOT reverse immediately. It must reach Floor 10 first.");

            WaitForUser(); // <--- GIVES TIME TO READ

            // Setup: Force Car 3 up
            var car3 = controller.GetElevators().ToList()[2];
            car3.AddRequest(10);
            Console.WriteLine("Sending Car 3 to Top Floor...");

            // Run a bit to get it moving
            RunDashboardSimulation(controller, durationTicks: 20);

            // Interrupt with new request
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[INTERRUPT] Requesting Floor 2 now!");
            Console.ResetColor();
            Thread.Sleep(1000);
            controller.RequestElevator(2);

            // Run until finished
            RunDashboardSimulation(controller, durationTicks: 100);

            Console.WriteLine("\nDemo Complete.");
        }

        // =========================================================
        // VISUALIZATION HELPERS
        // =========================================================

        static void WaitForUser()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n>> Press ENTER to Run Simulation <<");
            Console.ResetColor();
            Console.ReadLine();
        }

        static void PrintHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($" {title}");
            Console.WriteLine("-------------------------------------------------");
            Console.ResetColor();
        }

        static void RunDashboardSimulation(ElevatorController controller, int durationTicks)
        {
            // Prepare the console area
            Console.CursorVisible = false; // Hide blinking cursor
            int top = Console.CursorTop;   // Remember where we started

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

                // Speed of animation: 1 tick == 1 second to reflect MovementTime/DoorTime values
                Thread.Sleep(1000);
            }

            Console.CursorVisible = true;
            Console.WriteLine(); // New line at end
        }
    }
}