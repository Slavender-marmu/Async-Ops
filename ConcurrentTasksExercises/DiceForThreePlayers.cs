using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Exercise04
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            int[] rolls = await Task.WhenAll(RollDiceAsync(), RollDiceAsync(), RollDiceAsync());
            stopwatch.Stop();

            int total = 0;
            for (int i = 0; i < rolls.Length; i++)
            {
                Console.WriteLine($"Player {i + 1}: {rolls[i]}");
                total += rolls[i];
            }

            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> RollDiceAsync()
        {
            await Task.Delay(1000);
            return Random.Shared.Next(1, 7);
        }
    }
}
