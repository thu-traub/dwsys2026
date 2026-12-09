using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace counter.Pages;

public class IndexModel : PageModel
{

    [BindProperty]
    public int Counter {set; get;}
    const string CookieName = "cnt";
    public void OnGet()
    {
    }

    public void OnPost()
    {
        ++Counter;
    }
}
