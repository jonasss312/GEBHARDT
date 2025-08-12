using GEBHARDT.Services.Implementations;
using GEBHARDT.Services.Strategies;

var appRunning = true;
var consoleInputService = new ConsoleInputService();
var consoleOutputService = new ConsoleOutputService();

while (appRunning)
{
    var initialDataInputs = consoleInputService.RequireInitialDataInputs();

    var strategies = new List<IElevatorStrategyGenerator>
    {
        new FifoElevatorStrategyGenerator(),
        new LessAvarageRequestWaitTimeElevatorStrategyGenerator(),
        new LessDirectionChangeElevatorStrategyGenerator(),
    };

    consoleOutputService.LogInitialInfo(initialDataInputs);

    foreach (var strategy in strategies)
    {
        var elevatorSimulationService = new ElevatorSimulationService(
            strategy,
            new ElevatorMovementService(),
            new ElevatorTimeTrackingService());
        elevatorSimulationService.Start(initialDataInputs);

        consoleOutputService.LogResults(elevatorSimulationService.GetResults());
    }

    appRunning = !consoleInputService.UserRequestedToEndApp();
}

