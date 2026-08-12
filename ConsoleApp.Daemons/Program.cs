// See https://aka.ms/new-console-template for more information
Console.WriteLine("Daemon Service Started. Monitoring incoming pipeline... Press Ctrl+C to stop.");

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (sender, eventArgs) =>
{
    Console.WriteLine("Cancellation requested. Stopping the daemon service...");
    cts.Cancel();
    eventArgs.Cancel = true; // Prevent the process from terminating immediately
};

try
{
    while(!cts.Token.IsCancellationRequested)
    {
        // Simulate checking a message broker or queue every 5 seconds
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} - Scanning message broker queue...");
        await Task.Delay(5000, cts.Token);
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Daemon service stopped gracefully.");
}
//catch (TaskCanceledException)
//{
//    Console.WriteLine("Daemon service stopped gracefully.");
//}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
finally
{
    cts.Dispose();
}

Console.WriteLine("Daemon Service has exited.");