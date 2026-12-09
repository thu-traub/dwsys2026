public class PersonDbTable : IPersonDb
{
    string SASUrl;
    public PersonDbTable(IConfiguration configuration)
    {
        SASUrl = configuration["SASUrl"]??"";
    }

    public Person? GetPersonById(long id)
    {
        return GetPersons().FirstOrDefault(p => p.Id == id);
    }

    public List<Person> GetPersons()
    {
        List<Person> PersonList;
        HttpClient httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        string json = httpClient.GetStringAsync(SASUrl).Result;
        var tpersons = System.Text.Json.JsonSerializer.Deserialize<TablePerson>(json); 
        PersonList = tpersons?.value ?? new List<Person>();
        return PersonList;
    }
}