using GEBHARDT.Models;

namespace GEBHARDT.Services.Implementations
{
    public class ConsoleInputService
    {
        private byte RequireCurrentFloorInput()
        {
            while (true)
            {
                Console.Write("Dabartinis aukštas: ");

                if (byte.TryParse(Console.ReadLine(), out byte currentFloor) && currentFloor >= 1 && currentFloor <= 10)
                {
                    Console.Clear();
                    return currentFloor;
                }

                Console.WriteLine("Leidžiami aukštai nuo 1 iki 10.");
            }
        }

        private byte[] RequireFloorRequestsInput(string title)
        {
            Console.WriteLine(title);

            while (true)
            {
                var input = Console.ReadLine();
                var parts = input.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

                try
                {
                    byte[] bytes = parts
                        .Select(p => byte.Parse(p.Trim()))
                        .ToArray();

                    if (bytes.Length == 0)
                    {
                        Console.WriteLine("Netinkama įvestis, įveskite bent vieną aukštą.");
                        continue;
                    }

                    if (bytes.Any(f => f < 1 || f > 10))
                    {
                        Console.WriteLine("Leidžiami aukštai nuo 1 iki 10.");
                        continue;
                    }

                    Console.Clear();
                    return bytes;
                }
                catch
                {
                    Console.WriteLine("Netinkama įvestis, įveskite aukštų numerius nuo 1 iki 10 atskirdami kableliu arba tarpu.");
                }
            }
        }

        public InitialDataInputs RequireInitialDataInputs()
        {
            var result = new InitialDataInputs();

            result.CurrentFloor = RequireCurrentFloorInput();
            result.OutsideFloorRequests = RequireFloorRequestsInput("Esami iškvietimai aukštuose (skaičius atskirtkite ',' (kableliu)):");
            result.InsideFloorRequests = RequireFloorRequestsInput("Esami aukštų pasirinkimai lifto viduje (skaičius atskirtkite ',' (kableliu)):");

            return result;
        }

        public bool UserRequestedToEndApp()
        {
            Console.WriteLine("Nordėdami sustabdyti programą paspauskite ESC mygtuką. Norėdami paleisti programą iš naujo paspauskite betkokį kitą mygtuką.");
            
            var key = Console.ReadKey();
            Console.Clear();

            return key.Key == ConsoleKey.Escape;
        }
    }
}
