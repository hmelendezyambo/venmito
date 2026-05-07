using venmito.Classes;

namespace venmito.Interfaces;

public interface IJsonService
{
    List<Person> GetPeople();
    List<Promotion> GetPromotions();
}