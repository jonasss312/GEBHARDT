using GEBHARDT.Models;

namespace GEBHARDT.Services.Interfaces
{
    public interface IElevatorSimulationService
    {
        void Start(InitialDataInputs initialDataInputs);
        ElevatorSimulationResults GetResults();
    }
}
