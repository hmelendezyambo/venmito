using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;

namespace venmito.Services;

public class ExcelService : IExcelService
{
    public List<Person> GetPeople() => ExcelHelper.ReadSheet<Person>("People");
}