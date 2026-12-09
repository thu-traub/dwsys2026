public class PersonDbJson : IPersonDb
{
    private List<Person> PersonList { get; set; } = new List<Person>();
    public PersonDbJson(IConfiguration configuration, ILogger<PersonDbJson> logger)
    {
        var json = System.IO.File.ReadAllText("data/person.json");
        var persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(json); 
        if (persons != null)
        {
            PersonList = persons;
        }
    }
    public Person? GetPersonById(long id)
    {
        return PersonList.FirstOrDefault(p => p.Id == id);
    }

    public List<Person> GetPersons()
    {
        return PersonList;
    }
}