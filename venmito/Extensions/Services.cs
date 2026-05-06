using venmito.Classes;
using venmito.Helpers;

namespace venmito.Extensions;

public static class Services
{
    public async static void TransformRawDataAndAddToCentralizedDataSource(this IServiceCollection services)
    {
        var dataTransformedFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Transformed", "VenmitoDatabase.xlsx");

        if (File.Exists(dataTransformedFilePath))
            File.Delete(dataTransformedFilePath);

        var peopleJson = await FileTransformHelper.TransformJsonFileIntoObject<Person>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "people.json"));

        var peopleYaml = await FileTransformHelper.TransformYamlFileIntoObject<Person>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "people.yml"));

        var people = peopleJson?.UnionBy(peopleYaml ?? [], p => p.Id).ToList() ?? [];

        var promotions = await FileTransformHelper.TransformCsvFileIntoObject<Promotion>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "promotions.csv"));
    }
}