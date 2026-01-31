# Elevator Control System (Simulation)

A deterministic, tick-based **elevator control system simulation** designed to demonstrate clean architecture, SOLID principles, and extensible dispatch logic using common design patterns.

This project intentionally focuses on **clarity, testability, and extensibility**, rather than real-world elevator safety, weight limits, or fire-control features.

---

## 🎯 Overview

**Purpose**

- Simulate elevator movement and pickup handling
- Demonstrate a clean separation of domain, application, and UI layers
- Showcase pluggable scheduling (dispatch) algorithms
- Enable deterministic, fast unit testing using a tick-driven clock

**Key Parameters (Configurable)**

- Floors: 10 (default)
- Elevators: 4 (default)
- Travel time per floor: 10 seconds
- Door dwell time: 10 seconds
- Time model: Tick-based  
  - `1 tick = 1 simulated second` (used in Console demo and tests)

---

## 🧠 Core Design Concepts

- **Tick-based simulation** instead of real time (`Thread.Sleep`)
- **Deterministic behavior** for predictable execution and testing
- **Strategy pattern** for dispatch logic
- **Clear layering**: Core (domain), Application, UI, Tests

---

## 📁 Project Structure

```
src/
 ├─ ElevatorSystem.Core
 │   ├─ Configuration.cs          # SystemConfig (TotalFloors, MovementTime, DoorTime)
 │   └─ Domain/
 │       ├─ IElevator.cs          # Elevator interface
 │       ├─ Elevator.cs           # Elevator implementation & state machine
 │       └─ Enums.cs              # Direction, ElevatorState
 │
 ├─ ElevatorSystem.Application
 │   ├─ ElevatorController.cs     # Orchestrates elevators & advances simulation
 │   ├─ IDispatchStrategy.cs      # Dispatch strategy interface
 │   └─ ProximityStrategy.cs      # Naive closest-elevator strategy
 │
 ├─ ElevatorSystem.ConsoleUI
 │   └─ Program.cs                # Interactive demo, scenarios, dashboard
 │
tests/
 └─ ElevatorSystem.Tests
     └─ ElevatorTests.cs           # Unit tests for timing, doors, strategy, no-yo-yo rule

Solution-level:
 └─ ElevatorSystem.sln             # References Core, Application, ConsoleUI, and Tests
```

---

## 🚦 Elevator Behavior

Each elevator is implemented as a **small state machine** with explicit states:

- **Idle** – waiting for requests
- **Moving** – traveling between floors
- **DoorsOpen** – doors open at a stop

### Time Progression

- Time advances only via the `Tick()` method
- Each tick represents one simulated second
- Movement and door delays are driven by internal timers (`_actionTimer`)

This design ensures:
- No reliance on real-time clocks
- Fully deterministic execution
- Easy unit testing

---

## 🧩 Request Handling

- Each elevator maintains a boolean stop array (`_stops`) indexed by floor
- Direction-aware checks ensure:
  - Elevators continue serving requests in the current direction
  - Direction reversals only occur when no pending stops exist ahead
- This avoids inefficient “yo-yo” movement

---

## 🧱 Design Patterns Used

### Strategy Pattern
- `IDispatchStrategy` defines how an elevator is selected
- `ProximityStrategy` selects the closest suitable elevator
- New scheduling algorithms can be added without modifying controller or elevator code

### Facade / Controller
- `ElevatorController` acts as the system facade
- Exposes simple operations:
  - Request an elevator
  - Advance the simulation
  - Enumerate elevator status

### Lightweight State Encapsulation
- Explicit `ElevatorState` enum
- Clear transition methods (`StartMoving`, `OpenDoors`, `CloseDoors`, etc.)
- Keeps state logic readable and explicit

### Dependency Injection
- Configuration and dispatch strategy are injected via constructors
- Improves testability, decoupling, and extensibility

---

## ✅ SOLID & Engineering Principles

- **Single Responsibility**  
  Domain, application, and UI concerns are separated into distinct projects.

- **Open / Closed**  
  New dispatch strategies can be added without modifying existing logic.

- **Encapsulation**  
  Elevator internals (timers, stop lists) are private; public API is minimal.

- **Testability**  
  Tick-based clock + DI enable fast, deterministic unit tests.

- **Separation of Concerns**  
  UI only reads state and submits requests; core logic is UI-agnostic.

---

## 🧪 Testing & Determinism

- Unit tests validate:
  - State transitions
  - Door timing
  - Dispatch strategy selection
  - No-yo-yo direction behavior
- Tests progress time by calling `Tick()`
- Recommendation: any future random request generator should be **seeded** for replayable tests

---

## ▶️ How to Run

### Build and test
```bash
dotnet build
dotnet test
```

### Run the console demo
```bash
dotnet run --project src/ElevatorSystem.ConsoleUI
```

### Configuration
Adjust the following in `Program.cs`:
- `TOTAL_FLOORS`
- `NUM_ELEVATORS`
- `MOVEMENT_DELAY`
- `DoorTime`

---

## ⚠️ Known Simplifications

- No passenger capacity or weight modeling
- No per-passenger destination tracking (boolean stops only)
- Floor calls are modeled as integers (no Up/Down call objects)
- Single-threaded tick model (not safe for concurrent real-time use)

