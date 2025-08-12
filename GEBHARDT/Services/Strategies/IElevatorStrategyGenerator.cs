
using GEBHARDT.Models;

namespace GEBHARDT.Services.Strategies
{
    public interface IElevatorStrategyGenerator
    {
        void GenerateElevatorStrategyPlan(ElevatorStrategyData strategyData);
        byte[] GetElevatorStrategy();
        byte[] GetElevatorStrategyPretty();
        string GetStrategyName();
    }
}
