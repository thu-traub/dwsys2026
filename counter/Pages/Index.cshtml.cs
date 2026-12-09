using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace counter.Pages;

public class IndexModel : PageModel
{
    private int? cnt;
    public int Counter {set; get;}
    const string SessionKey = "cnt";
    public void OnGet(int counter)
    {
        Counter = counter + 1;
    }

    public void OnPost()
    {
            cnt = HttpContext.Session.GetInt32(SessionKey);
            if (cnt == null) cnt = 0;
            Counter = cnt.Value + 1;
            HttpContext.Session.SetInt32(SessionKey, Counter);        
    }
}
