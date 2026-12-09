public interface IPersonDb
{
    List<Person> GetPersons();
    Person? GetPersonById(long id);
}