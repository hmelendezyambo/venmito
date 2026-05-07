using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;

namespace venmito.Services;

public class JsonService : IJsonService
{
    public List<Person> GetPeople() => JsonHelper.ReadNode<Person>("People");
}