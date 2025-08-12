using GEBHARDT.Helpers;
using GEBHARDT.Models;
using System.Linq;

namespace GEBHARDT.Services.Strategies
{
    public class LessAvarageRequestWaitTimeElevatorStrategyGenerator : IElevatorStrategyGenerator
    {
        private byte[] _strategyPlan = Array.Empty<byte>();

        public void GenerateElevatorStrategyPlan(ElevatorStrategyData strategyData)
        {
            var requests = ElevatorStrategyHelper.MergeRequests(strategyData.InsideFloorRequests, strategyData.OutsideFloorRequests);

            var mostValuedFloorRequests = GetMostValuedFloorRequests(requests, strategyData.CurrentFloor);

            _strategyPlan = GetStrategyFromMostValuedFloorRequests(mostValuedFloorRequests);
        }

        private GroupedElevatorFloorRequest[] GetMostValuedFloorRequests(byte[] requestsArray, byte currentFloor)
        {
            var groupedFloors = requestsArray.GroupBy(x => x)
               .Select(x => new GroupedElevatorFloorRequest
               {
                   Floor = x.Key,
                   Count = x.Count(),
                   Cost = double.MaxValue
               }).ToList();

            var mostValuedFloorRequests = new List<GroupedElevatorFloorRequest>();
            while (groupedFloors.Count > 0)
            {
                var smallestCostFloor = GetSmallestCost(groupedFloors, currentFloor);
                if (smallestCostFloor == null)
                    break;

                mostValuedFloorRequests.Add(smallestCostFloor);
                groupedFloors.Remove(smallestCostFloor);
                currentFloor = smallestCostFloor.Floor;
            }

            return mostValuedFloorRequests.ToArray();
        }

        private byte[] GetStrategyFromMostValuedFloorRequests(GroupedElevatorFloorRequest[] mostValuedFloorRequests)
        {
            var result = Array.Empty<byte>();
            foreach (var floor in mostValuedFloorRequests)
            {
                byte[] repeatedRequests = Enumerable.Repeat(floor.Floor, floor.Count).ToArray();
                result = ElevatorStrategyHelper.MergeRequests(result, repeatedRequests);
            }
            return result;
        }

        private GroupedElevatorFloorRequest? GetSmallestCost(List<GroupedElevatorFloorRequest> requests, byte currentFloor)
        {
            foreach (var req in requests)
            {
                if (currentFloor == req.Floor)
                {
                    req.Cost = (double)0.5 / req.Count;
                    continue;
                }
                req.Cost = (double)Math.Abs(req.Floor - currentFloor) / req.Count;
            }
            return requests.MinBy(x => x.Cost);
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
            return "Mažiausio keleivių vidutinio laukimo laiko strategija";
        }
    }
}
