namespace ElevatorSystem.Core.Domain
{
    public interface IElevator
    {
        int Id { get; }
        int CurrentFloor { get; }
        Direction CurrentDirection { get; }
        ElevatorState State { get; }
        void AddRequest(int floor);
        void Tick();
        string GetStatus();
    }
}