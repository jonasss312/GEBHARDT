using GEBHARDT.Models;

namespace GEBHARDT.Services.Implementations
{
    public class ElevatorTimeTrackingService : IElevatorTimeTrackingService
    {
        private byte? _previousFloor { get; set; }
        private int _totalTimeInSeconds { get; set; }
        private List<int> _requestedFloorWaitTimesInSeconds { get; set; } = new List<int>();

        public void TrackTime(Elevator elevator)
        {
            if (_previousFloor == elevator.TargetFloor)
            {
                _requestedFloorWaitTimesInSeconds.Add(_totalTimeInSeconds);
                return;
            }

            if (elevator.CurrentFloor != elevator.TargetFloor)
            {
                int floorDifference = Math.Abs(elevator.CurrentFloor - elevator.TargetFloor);
                _totalTimeInSeconds += floorDifference * elevator.SecondsPerFloor;
            }

            _totalTimeInSeconds += elevator.SecondsPerFloorStop;
            _requestedFloorWaitTimesInSeconds.Add(_totalTimeInSeconds);
            _previousFloor = elevator.TargetFloor;
        }

        public int GetTotalTimeInSeconds()
        {
            return _totalTimeInSeconds;
        }

        public double GetAverageRequestedFloorWaitTimeInSeconds()
        {
            return _requestedFloorWaitTimesInSeconds.DefaultIfEmpty(0).Average();
        }

        public int GetTotalRequestedFloorWaitTimeInSeconds()
        {
            return _requestedFloorWaitTimesInSeconds.Sum();
        }
    }
}
