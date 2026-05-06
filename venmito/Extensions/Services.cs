using venmito.Classes;
using venmito.Converters;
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

        var promotions = await FileTransformHelper.TransformCsvFileIntoObject<Promotion, PromotionCsvMap>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "promotions.csv"));

        var transactions = await FileTransformHelper.TransformXmlFileIntoObject(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "transactions.xml"),
            rootElement: "transaction",
            mapper: t => new Transaction
            {
                Id = int.TryParse(t.Attribute("id")?.Value, out var id) ? id : 0,
                PhoneNumber = t.Element("phone")?.Value?.Replace("-", "") ?? string.Empty,
                StoreName = t.Element("store")?.Value ?? string.Empty,
                Date = DateTime.TryParse(t.Element("date")?.Value, out var date) ? date : default,
                Items = t.Element("items")?
                    .Elements("item")
                    .Select(i => new Item
                    {
                        Name = i.Element("item")?.Value ?? string.Empty,
                        Price = decimal.TryParse(i.Element("price")?.Value, out var price) ? price : 0,
                        PricePerItem = decimal.TryParse(i.Element("price_per_item")?.Value, out var ppi) ? ppi : 0,
                        Quantity = int.TryParse(i.Element("quantity")?.Value, out var qty) ? qty : 0
                    }).ToList() ?? []
            });
    }
}