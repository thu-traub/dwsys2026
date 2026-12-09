using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personlist.Pages;

public class IndexModel : PageModel
{
    public void OnGet()
    {
        string json = System.IO.File.ReadAllText("data/person.json");
        var persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(json); 
        if (persons != null) foreach (var person in persons)
        {
            // Do something with each person, e.g., print their name
            Console.WriteLine("Name: " + person.Name);
            Console.WriteLine("Age: " + person.Age);
            Console.WriteLine("Email: " + person.Email);
        }
    }
}
