public class TimeService : ITime
{
    public string CurrentTime()
    {
        return DateTime.Now.ToString();
    }
}