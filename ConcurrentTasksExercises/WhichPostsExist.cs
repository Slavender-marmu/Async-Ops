using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Exercise16
{
    class Program
    {
        static async Task Main()
        {
            int[] ids = { 1, 50, 100, 101, 500 };
            using HttpClient client = new HttpClient();
            List<Task<HttpResponseMessage>> tasks = new List<Task<HttpResponseMessage>>();

            foreach (int id in ids)
            {
                tasks.Add(client.GetAsync("https://jsonplaceholder.typicode.com/posts/" + id));
            }

            HttpResponseMessage[] responses = await Task.WhenAll(tasks);
            int count = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                using HttpResponseMessage response = responses[i];
                Console.WriteLine($"Post {ids[i]}: {(int)response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    count++;
                }
            }

            Console.WriteLine($"Found {count} of {ids.Length} posts.");
        }
    }
}
