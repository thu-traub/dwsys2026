public class TimeService : ITime
{
    public string CurrentTime { set; get; } = DateTime.Now.ToString();
    public TimeService(ILogger<TimeService> logger)
    {
        logger.LogInformation("TimeService created");
    }
}