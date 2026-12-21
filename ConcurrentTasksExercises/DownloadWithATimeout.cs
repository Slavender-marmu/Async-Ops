using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Exercise12
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Timeout (ms): ");
            int timeout = int.Parse(Console.ReadLine()!);

            using HttpClient client = new HttpClient();
            string url = "https://jsonplaceholder.typicode.com/photos";
            Task<string> download = client.GetStringAsync(url);
            Task delay = Task.Delay(timeout);
            Task finished = await Task.WhenAny(download, delay);

            if (finished == delay)
            {
                Console.WriteLine($"Timeout! No answer in {timeout} ms.");
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
    }
}
