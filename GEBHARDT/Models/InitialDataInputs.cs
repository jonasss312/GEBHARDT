namespace GEBHARDT.Models
{
    public class InitialDataInputs
    {
        public byte CurrentFloor { get; set; }
        public byte[] InsideFloorRequests { get;set ; } = Array.Empty<byte>();
        public byte[] OutsideFloorRequests { get; set; } = Array.Empty<byte>();
    }
}
