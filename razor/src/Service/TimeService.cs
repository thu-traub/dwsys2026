using Microsoft.Extensions.Options;

public class TimeService : ITime
{
    private readonly IConfiguration configuration;
    private readonly IOptions<AppSettings> options;

    public string CurrentTime()
    { 
        return options.Value.Message.De + " = " + DateTime.Now.ToString();
    }

    public TimeService(ILogger<TimeService> logger, IConfiguration configuration, IOptions<AppSettings> options)
    {
        logger.LogInformation("TimeService created");
        this.configuration = configuration;
        this.options = options;
    }
}