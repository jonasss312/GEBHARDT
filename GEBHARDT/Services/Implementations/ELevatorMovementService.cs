using GEBHARDT.Models;
using GEBHARDT.Services.Interfaces;

namespace GEBHARDT.Services.Implementations
{
    public class ElevatorMovementService : IElevatorMovementService
    {
        private int _directionChangeTimes { get; set; }

        public void SendElevatorToFloor(Elevator elevator, byte targetFloor)
        {
            if (targetFloor == elevator.TargetFloor)
            {
                return;
            }

            if (elevator.Direction == Enums.ElevatorDirectionEnum.IDLE && elevator.CurrentFloor == targetFloor)
            {
                elevator.TargetFloor = targetFloor;
                return;
            }

            var elevatorDirection = targetFloor > elevator.CurrentFloor
               ? Enums.ElevatorDirectionEnum.UP
               : Enums.ElevatorDirectionEnum.DOWN;

            if (elevator.Direction != elevatorDirection)
            {
                if (elevator.Direction != Enums.ElevatorDirectionEnum.IDLE)
                {
                    _directionChangeTimes++;
                }

                elevator.Direction = elevatorDirection;
            }

            elevator.TargetFloor = targetFloor;
        }

        public void MoveElevatorToFloor(Elevator elevator)
        {
            elevator.CurrentFloor = elevator.TargetFloor;
        }

        public int GetDirectionChangeTimes()
        {
            return _directionChangeTimes;
        }
    }
}
