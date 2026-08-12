// See https://aka.ms/new-console-template for more information
// <!-- Changed to .Sdk.Web in Project file to use
// var builder = Host.CreateApplicationBuilder(args); -->
using ConsoleApp.SelfHostedServices;


Console.WriteLine("Initializing Self-Hosted Console Service...");

//var builder = WebApplication.CreateBuilder(args); //REST APIs, Minimal APIs, Blazor, MVC
var builder = Host.CreateApplicationBuilder(args); //Worker Services, Console Apps, Daemons
                                                   // No HTTP Server (Kestrel) (Requires manual addition)
                                                   // No Middleware (Requires manual addition)
                                                   // No wwwroot tracking

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));
builder.Services.Configure<SomeApiOptions>(builder.Configuration.GetSection(SomeApiOptions.SectionName));

builder.Services.AddHostedService<ConfigurationReport>();

var app = builder.Build();

//this option work with WebApplication.CreateBuilder(args)
// 2. Define an API endpoint directly in your console app
//app.MapGet("/status", () => new {
//    Status = "Online",
//    Timestamp = DateTime.UtcNow,
//    Message = "Hello from a self-hosted C# console app!"
//});

//Console.WriteLine("Kestrel web server is starting up...");

// 3. This blocks execution and runs the server background listening loop indefinitely.
// Execution will NOT pass this line until the application is stopped/killed.
app.Run();

// This line is only reached when the server is explicitly shut down (e.g., Ctrl+C)
Console.WriteLine("Server has stopped. Console application exiting cleanly.");
