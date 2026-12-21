using System;
using System.Threading.Tasks;

namespace Exercise13
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Ticket number: ");
            int number = int.Parse(Console.ReadLine()!);

            try
            {
                string result = await CheckTicketAsync(number);
                Console.WriteLine(result);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("Next, please!");
        }

        static async Task<string> CheckTicketAsync(int number)
        {
            await Task.Delay(500);
            if (number <= 0)
            {
                throw new ArgumentException("Invalid ticket number");
            }

            return $"Ticket {number} is valid";
        }
    }
}
