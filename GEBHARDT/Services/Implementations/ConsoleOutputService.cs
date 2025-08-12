using GEBHARDT.Models;

namespace GEBHARDT.Services.Implementations
{
    public class ConsoleOutputService
    {
        public void LogInitialInfo(InitialDataInputs initialDataInputs)
        {
            Console.WriteLine(new string('*', 40));
            Console.WriteLine($"Pradinė informacija:");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Dabartinis aukštas: {initialDataInputs.CurrentFloor}");
            Console.WriteLine($"Esami iškvietimai aukštuose: {string.Join(", ", initialDataInputs.OutsideFloorRequests)}");
            Console.WriteLine($"Esami aukštų pasirinkimai lifto viduje: {string.Join(", ", initialDataInputs.InsideFloorRequests)}");
            Console.WriteLine(new string('*', 40));
        }

        public void LogResults(ElevatorSimulationResults elevatorResults)
        {
            Console.WriteLine(new string('*', 40));
            Console.WriteLine($"Rezultatai (Strategija: {elevatorResults.StrategyName}):");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"1) Aukštų planas: {string.Join(" => ", elevatorResults.StrategyPlan)}");
            Console.WriteLine($"2) Kelionės trukmė (s): {elevatorResults.TotalTimeInSeconds}");
            Console.WriteLine($"3) Bendras laukimas (s): {elevatorResults.TotalRequestedFloorWaitTimeInSeconds}");
            Console.WriteLine($"   Vidutinis laukimas (s): {Math.Round(elevatorResults.AverageRequestedFloorWaitTimeInSeconds, 2)}");
            Console.WriteLine($"4) Krypties keitimai: {elevatorResults.DirectionChangeTimes}");
            Console.WriteLine(new string('*', 40));
        }
    }
}
