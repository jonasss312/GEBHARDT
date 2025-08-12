using GEBHARDT.Helpers;
using GEBHARDT.Models;

namespace GEBHARDT.Services.Strategies
{
    public class LessDirectionChangeElevatorStrategyGenerator : IElevatorStrategyGenerator
    {
        private byte[] _strategyPlan = Array.Empty<byte>();

        public void GenerateElevatorStrategyPlan(ElevatorStrategyData strategyData)
        {
            var result = ElevatorStrategyHelper.MergeRequests(strategyData.InsideFloorRequests, strategyData.OutsideFloorRequests);

            _strategyPlan = GetElevatorStrategyPlan(result, strategyData.CurrentFloor);
        }

        private byte[] GetElevatorStrategyPlan(byte[] result, byte currentFloor)
        {
            var upperDirectionRequests = ElevatorStrategyHelper.SortFloors(result.Where(x => x >= currentFloor).ToArray());
            var lowerDirectionRequests = ElevatorStrategyHelper.SortFloors(result.Where(x => x < currentFloor).ToArray(), true);

            return ElevatorStrategyHelper.MergeRequests(upperDirectionRequests, lowerDirectionRequests);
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
            return "Mažiausia krypčių pasikeitimo strategija";
        }
    }
}
