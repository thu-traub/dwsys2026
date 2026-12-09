public class PersonDbTable : IPersonDb
{
    private readonly ILogger<PersonDbTable> logger;
    string SASUrl;
    public PersonDbTable(IConfiguration configuration, ILogger<PersonDbTable> logger)
    {
        SASUrl = configuration["SASUrl"]??"";
        this.logger = logger;
    }

    public Person? GetPersonById(long id)
    {
        return GetPersons().FirstOrDefault(p => p.Id == id);
    }

    public List<Person> GetPersons()
    {
        logger.LogInformation("Fetching persons from SAS URL: {SASUrl}", SASUrl);
        List<Person> PersonList;
        HttpClient httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        string json = httpClient.GetStringAsync(SASUrl).Result;
        var tpersons = System.Text.Json.JsonSerializer.Deserialize<TablePerson>(json); 
        PersonList = tpersons?.value ?? new List<Person>();
        return PersonList;
    }
}