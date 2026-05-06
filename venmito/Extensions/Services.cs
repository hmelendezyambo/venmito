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

        var people = await FileTransformHelper.TransformJsonFileIntoObject<Person>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "people.json"));
    }
}