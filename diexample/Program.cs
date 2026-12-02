using Microsoft.Extensions.DependencyInjection;

class Program
{
    private static void Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITimeService, TimeService2>();
        services.AddSingleton<IRun, App>();
        var serviceProvider = services.BuildServiceProvider();
        IRun? app = serviceProvider.GetService<IRun>();
        if (app == null)
        {
            throw new Exception("App not found");
        }
        app.Run();
    }
}

interface IRun
{
    void Run();
}

class App : IRun
{
    private readonly ITimeService timeService;

    public App(ITimeService timeService)
    {
        this.timeService = timeService;
    }
    public void Run()
    {
        Console.WriteLine("Current time: " + timeService.GetCurrentTime());
    }
}

interface ITimeService
{
    String GetCurrentTime();
}
class TimeService : ITimeService
{
    public String GetCurrentTime()
    {
        return DateTime.Now.ToString();
    }
}

class TimeService2 : ITimeService
{
    public String GetCurrentTime()
    {
        return DateTime.Now.ToShortDateString().ToString();
    }
}