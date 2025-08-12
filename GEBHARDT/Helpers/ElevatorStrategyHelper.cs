using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEBHARDT.Helpers
{
    public static class ElevatorStrategyHelper
    {
        public static byte[] MergeRequests(byte[] firstRequestArray, byte[] secondRequestArray)
        {
            byte[] result = new byte[firstRequestArray.Length + secondRequestArray.Length];
            Buffer.BlockCopy(firstRequestArray, 0, result, 0, firstRequestArray.Length);
            Buffer.BlockCopy(secondRequestArray, 0, result, firstRequestArray.Length, secondRequestArray.Length);
            return result;
        }

        public static byte[] RemoveRepeatingInRowDuplicateRequests(byte[] requests)
        {
            return requests.Where((value, index) => index == 0 || value != requests[index - 1]).ToArray();
        }

        public static byte[] SortFloors(byte[] floors, bool descending = false)
        {
            Array.Sort(floors);
            if (descending)
            {
                Array.Reverse(floors);
            }
            return floors;
        }
    }
}
