namespace ConsoleApp.SelfHostedServices;

public class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";
    public string? AppDatabase { get; set; }
}
