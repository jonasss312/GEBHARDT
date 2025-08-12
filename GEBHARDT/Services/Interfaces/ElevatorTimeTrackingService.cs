using GEBHARDT.Models;

namespace GEBHARDT.Services
{
    public interface IElevatorTimeTrackingService
    {
        void TrackTime(Elevator elevator);
        int GetTotalTimeInSeconds();
        double GetAverageRequestedFloorWaitTimeInSeconds();
        int GetTotalRequestedFloorWaitTimeInSeconds();
    }
}
