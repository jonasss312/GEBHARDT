using GEBHARDT.Models;
using GEBHARDT.Services.Interfaces;
using GEBHARDT.Services.Strategies;

namespace GEBHARDT.Services.Implementations
{
    public class ElevatorSimulationService : IElevatorSimulationService
    {
        private readonly IElevatorStrategyGenerator _elevatorStrategyGenerator;
        private readonly IElevatorTimeTrackingService _elevatorTimeTrackingService;
        private readonly IElevatorMovementService _elevatorMovementService;

        public ElevatorSimulationService(
            IElevatorStrategyGenerator elevatorStrategyGenerator,
            IElevatorMovementService elevatorMovementService,
            IElevatorTimeTrackingService elevatorTimeTrackingService
            )
        {
            _elevatorStrategyGenerator = elevatorStrategyGenerator;
            _elevatorMovementService = elevatorMovementService;
            _elevatorTimeTrackingService = elevatorTimeTrackingService;
        }

        public void Start(InitialDataInputs initialDataInputs)
        {
            var simulationSetup = GetElevatorSimulationSetup(initialDataInputs);

            _elevatorStrategyGenerator.GenerateElevatorStrategyPlan(simulationSetup.StrategyData);
            var strategyPlan = _elevatorStrategyGenerator.GetElevatorStrategy();

            ExecutePlan(simulationSetup.Elevator, strategyPlan);
        }

        private ElevatorSimulationSetup GetElevatorSimulationSetup(InitialDataInputs initialDataInputs)
        {
            return new ElevatorSimulationSetup
            {
                Elevator = new Elevator
                {
                    CurrentFloor = initialDataInputs.CurrentFloor,
                    Direction = Enums.ElevatorDirectionEnum.IDLE,
                    SecondsPerFloor = 1,
                    SecondsPerFloorStop = 2
                },
                StrategyData = new ElevatorStrategyData
                {
                    OutsideFloorRequests = initialDataInputs.OutsideFloorRequests,
                    InsideFloorRequests = initialDataInputs.InsideFloorRequests,
                    CurrentFloor = initialDataInputs.CurrentFloor
                }
            };
        }

        private void ExecutePlan(Elevator elevator, byte[] strategyPlan)
        {
            foreach (var floor in strategyPlan)
            {
                _elevatorMovementService.SendElevatorToFloor(elevator, floor);
                _elevatorTimeTrackingService.TrackTime(elevator);
                _elevatorMovementService.MoveElevatorToFloor(elevator);
            }
        }

        public ElevatorSimulationResults GetResults()
        {
            return new ElevatorSimulationResults
            {
                StrategyName = _elevatorStrategyGenerator.GetStrategyName(),
                StrategyPlan = _elevatorStrategyGenerator.GetElevatorStrategyPretty(),
                TotalTimeInSeconds = _elevatorTimeTrackingService.GetTotalTimeInSeconds(),
                TotalRequestedFloorWaitTimeInSeconds = _elevatorTimeTrackingService.GetTotalRequestedFloorWaitTimeInSeconds(),
                AverageRequestedFloorWaitTimeInSeconds = _elevatorTimeTrackingService.GetAverageRequestedFloorWaitTimeInSeconds(),
                DirectionChangeTimes = _elevatorMovementService.GetDirectionChangeTimes()
            };
        }
    }
}
