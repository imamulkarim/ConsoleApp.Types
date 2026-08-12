using Microsoft.Extensions.Options;

namespace ConsoleApp.SelfHostedServices;

public class ConfigurationReport(
    IOptions<DatabaseOptions> databaseOptions,
    IOptions<SomeApiOptions> someApiOptions,
    IHostApplicationLifetime applicationLifetime,
    ILogger<ConfigurationReport> _logger
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine($"Database Connection String: {databaseOptions.Value.AppDatabase ?? "Not configured"}");
        Console.WriteLine($"Some API Key: {someApiOptions.Value.Key ?? "Not configured"}");
        Console.WriteLine();

        //applicationLifetime.StopApplication(); // Stop the application after reporting configuration

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

            // Pauses execution for 5 seconds before repeating
            await Task.Delay(5000, stoppingToken);
        }

        //return Task.CompletedTask;
    }

    private static string Descibe(string? value) => string.IsNullOrWhiteSpace(value) ? "Not configured" : $"Configured ({value.Length}) characters" ;
}
