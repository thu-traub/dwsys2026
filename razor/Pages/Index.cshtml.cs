using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> logger;
    private readonly ITime time;

    public string CurrentTime { get; set; } = DateTime.Now.ToString();

    public IndexModel(ILogger<IndexModel> logger, ITime time)
    {
        this.logger = logger;
        this.time = time;
    }
    public void OnGet()
    {
        //Console.WriteLine("Get called");
        CurrentTime = time.CurrentTime();
        logger.LogInformation("Get called");
    }
}
