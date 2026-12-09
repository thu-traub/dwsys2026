using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personlist.Pages;

public class IndexModel : PageModel
{
    public List<Person> PersonList { get; set; } = new List<Person>();
    public async Task OnGet()
    {
        //string json = System.IO.File.ReadAllText("data/person.json");
        // string url = "https://thudwsys.table.core.windows.net/person?sv=2026-02-06&ss=t&srt=sco&sp=rl&se=2027-02-09T17:03:21Z&st=2026-12-09T08:48:21Z&spr=https&sig=M2ly0cA9IP115hH9eFEL640AAKJfivkVoxsxTF2lQVI%3D";
        // HttpClient httpClient = new HttpClient();
        // httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        // string json = await httpClient.GetStringAsync(url);
        // var tpersons = System.Text.Json.JsonSerializer.Deserialize<TablePerson>(json); 
        // var persons = tpersons?.value;

        var json = System.IO.File.ReadAllText("data/person.json");
        var persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(json); 
        if (persons != null)
        {
            PersonList = persons;
        }
    }
}
