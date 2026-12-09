using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace binding.Pages;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)] 
    public Person person { get; set; } = new Person();
    public void OnGet()
    {

    }
}

public class Person
{
    public string lastname { get; set; } = "";
    public string firstname { get; set; } = "";
}