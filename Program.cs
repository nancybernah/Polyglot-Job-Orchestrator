using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CsharpApi
{
    public class JobRequest
    {
        public string JobId { get; set;}
        public string Data { get; set; }
    }

    class Program
    {
        // HttpClient is used to send network requests. 
        // Best practice is to reuse a single instance.
        private static readonly HttpClient client = new HttpClient();

        // Notice we changed Main to 'async Task' so we can use network await operations safely
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== C# HTTP NETWORK PRODUCER ===");
            string pythonEndpoint = "http://127.0.0.1:8000/process";

            while (true)
            {
                Console.WriteLine("\nEnter data to send to Python (or type 'exit'):");
                string input = Console.ReadLine();

                if (input?.ToLower() == "exit") break;
                if (string.IsNullOrWhiteSpace(input)) continue;

                string jobId = Guid.NewGuid().ToString().Substring(0, 8);

                // 1. Pack our data contract payload
                var payload = new JobRequest
                {
                    JobId = jobId,
                    Data = input
                };

                // 2. Serialize our C# object into a raw JSON string
                string jsonString = JsonSerializer.Serialize(payload);
                
                // 3. Wrap it inside an HTTP Content body specifying it is JSON text
                var httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                try
                {
                    Console.WriteLine($"[C#] Sending Job {jobId} over the network to Python...");
                    
                    // 4. Send the POST request asynchronously and await the response back
                    HttpResponseMessage response = await client.PostAsync(pythonEndpoint, httpContent);
                    
                    // Ensure we got an HTTP status code 200 (Success)
                    response.EnsureSuccessStatusCode(); 

                    // 5. Read the response string Python sent back
                    string responseJson = await response.Content.ReadAsStringAsync();
                    
                    Console.WriteLine($"[C#] Python Network Response received successfully!");
                    Console.WriteLine($"[C#] Final Output from Python: {responseJson}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[C# ERROR] Could not talk to Python microservice: {ex.Message}");
                }
            }
        }
    }
}
