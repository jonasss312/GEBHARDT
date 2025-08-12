using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEBHARDT.Models
{
    public class GroupedElevatorFloorRequest
    {
        public byte Floor { get; set; }
        public int Count { get; set; }
        public double Cost { get; set; }
    }
}
