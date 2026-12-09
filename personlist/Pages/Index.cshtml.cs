using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personlist.Pages;

public class IndexModel : PageModel
{
    private readonly IPersonDb _personDb;
    public List<Person> PersonList { get; set; } = new List<Person>();

    public IndexModel(IPersonDb personDb)
    {
        _personDb = personDb;
    }
    public async Task OnGet()
    {
        PersonList = _personDb.GetPersons();
    }
}
