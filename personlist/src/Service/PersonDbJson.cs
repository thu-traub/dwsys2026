public class PersonDbJson : IPersonDb
{
    private readonly ILogger<PersonDbJson> logger;

    private List<Person> PersonList { get; set; } = new List<Person>();
    public PersonDbJson(IConfiguration configuration, ILogger<PersonDbJson> logger)
    {
        this.logger = logger;
        string filename = configuration["JsonFile"] ?? "data/person.json";
        if (!File.Exists(filename))
        {
            logger.LogError("JSON file not found: {Filename}", filename);
            return;
        }
        logger.LogInformation("Reading JSON file: {Filename}", filename);
        var json = System.IO.File.ReadAllText(filename);
        var persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(json); 
        if (persons != null)
        {
            PersonList = persons;
        }
    }
    public Person? GetPersonById(long id)
    {
        logger.LogInformation("Getting person by ID: {Id}", id);
        return PersonList.FirstOrDefault(p => p.Id == id);
    }

    public List<Person> GetPersons()
    {
        logger.LogInformation("Returning list of persons, count: {Count}", PersonList.Count);
        return PersonList;
    }
}