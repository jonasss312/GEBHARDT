using GEBHARDT.Enums;

namespace GEBHARDT.Models
{
    public class Elevator
    {
        public byte CurrentFloor { get; set; }
        public byte TargetFloor { get; set; }
        public ElevatorDirectionEnum Direction { get; set; }
        public int SecondsPerFloor { get; set; }
        public int SecondsPerFloorStop { get; set; }
    }
}
