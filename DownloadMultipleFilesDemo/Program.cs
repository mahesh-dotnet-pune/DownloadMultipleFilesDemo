using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace DownloadMultipleFilesDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Download Multiple Files Concurrently ===\n");

            // Step 1: Create a list of URLs
            List<string> urls = new List<string>
            {
                "https://jsonplaceholder.typicode.com/todos/1",
                "https://jsonplaceholder.typicode.com/todos/2",
                "https://jsonplaceholder.typicode.com/todos/3",
                "https://jsonplaceholder.typicode.com/todos/4",
                "https://jsonplaceholder.typicode.com/todos/5"
            };

            // Folder to save downloads
            string downloadPath = Path.Combine(Directory.GetCurrentDirectory(), "Downloads");
            Directory.CreateDirectory(downloadPath);

            // Step 2: Start timer
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Step 3: Start a Task for each download
            List<Task> downloadTasks = new List<Task>();
            using (HttpClient client = new HttpClient())
            {
                int index = 1;
                foreach (var url in urls)
                {
                    int fileNumber = index++; // local copy for closure
                    string filePath = Path.Combine(downloadPath, $"file_{fileNumber}.json");

                    // Start download as a Task
                    Task downloadTask = Task.Run(async () =>
                    {
                        Console.WriteLine($"Downloading {url}...");
                        var response = await client.GetAsync(url);
                        var content = await response.Content.ReadAsStringAsync();
                        await WriteAllTextAsync(filePath, content);
                        Console.WriteLine($"Download complete: file_{fileNumber}.json");
                    });

                    downloadTasks.Add(downloadTask);
                }

                // Step 4: Wait for all downloads to complete
                await Task.WhenAll(downloadTasks);
            }

            stopwatch.Stop();

            Console.WriteLine($"\nAll downloads completed!");
            Console.WriteLine($"Total time taken: {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine($"\nFiles saved at: {downloadPath}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Add this helper method for async file writing
        private static async Task WriteAllTextAsync(string path, string contents)
        {
            using (var writer = new StreamWriter(path, false))
            {
                await writer.WriteAsync(contents);
            }
        }
    }
}
