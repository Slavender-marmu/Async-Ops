using System;
using System.Threading;
using System.Threading.Tasks;

namespace Exercise19
{
    class Program
    {
        static SemaphoreSlim printer = new SemaphoreSlim(1, 1);

        static async Task Main()
        {
            await Task.WhenAll(PrintAsync("Ana"), PrintAsync("Boris"), PrintAsync("Maria"));
            Console.WriteLine("All pages printed.");
        }

        static async Task PrintAsync(string name)
        {
            await printer.WaitAsync();
            try
            {
                await Task.Delay(500);
                Console.WriteLine($"{name}'s page printed");
            }
            finally
            {
                printer.Release();
            }
        }
    }
}
