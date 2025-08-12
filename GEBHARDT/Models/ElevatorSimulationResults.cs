namespace GEBHARDT.Models
{
    public class ElevatorSimulationResults
    {
        public string StrategyName { get; set; } = "Neturi pavadinimo";
        public byte[] StrategyPlan { get; set; } = Array.Empty<byte>();
        public int TotalTimeInSeconds { get; set; }
        public int TotalRequestedFloorWaitTimeInSeconds { get; set; }
        public double AverageRequestedFloorWaitTimeInSeconds { get; set; }
        public int DirectionChangeTimes { get; set; }
    }
}
