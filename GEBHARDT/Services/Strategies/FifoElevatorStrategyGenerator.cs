using GEBHARDT.Helpers;
using GEBHARDT.Models;

namespace GEBHARDT.Services.Strategies
{
    public class FifoElevatorStrategyGenerator : IElevatorStrategyGenerator
    {
        private byte[] _strategyPlan = Array.Empty<byte>();

        public void GenerateElevatorStrategyPlan(ElevatorStrategyData strategyData)
        {
            _strategyPlan = ElevatorStrategyHelper.MergeRequests(strategyData.InsideFloorRequests, strategyData.OutsideFloorRequests);
        }

        public byte[] GetElevatorStrategy()
        {
            return _strategyPlan;
        }

        public byte[] GetElevatorStrategyPretty()
        {
            return ElevatorStrategyHelper.RemoveRepeatingInRowDuplicateRequests(_strategyPlan);
        }

        public string GetStrategyName()
        {
            return "FIFO";
        }
    }
}
