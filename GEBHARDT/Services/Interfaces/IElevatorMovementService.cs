using GEBHARDT.Models;

namespace GEBHARDT.Services.Interfaces
{
    public interface IElevatorMovementService
    {
        void SendElevatorToFloor(Elevator elevator, byte targetFloor);
        void MoveElevatorToFloor(Elevator elevator);
        int GetDirectionChangeTimes();
    }
}
