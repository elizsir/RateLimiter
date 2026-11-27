using Microsoft.Extensions.Configuration;
using UserRequestsKafkaGenerator.Services;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

using var producer = new KafkaProducerService(config["Kafka:BootstrapServers"]!, config["Kafka:Topic"]!);
using var scheduler = new RequestJobScheduler(producer);

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var cmd = parts[0].ToLower();

    if (cmd == "exit") break;

    try
    {
        if (cmd == "add" && parts.Length == 4)
        {
            scheduler.Add(int.Parse(parts[1]), parts[2], int.Parse(parts[3]));
            Console.WriteLine("OK");
        }
        else if (cmd == "update" && parts.Length == 5)
        {
            scheduler.Update(int.Parse(parts[1]), parts[2], parts[3], int.Parse(parts[4]));
            Console.WriteLine("OK");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}