using venmito.Classes;
using venmito.Converters;
using venmito.Helpers;
using Person = venmito.Classes.Person;

namespace venmito.Extensions;

public static class Services
{
    public async static Task TransformRawDataAndAddToCentralizedDataSource(this IServiceCollection services, IConfiguration configuration)
    {
        var dataTransformedSourcePath = GlobalHelper.GetJsonFullPath();

        bool.TryParse(configuration["OverrideJsonFile"], out var overrideJsonFile);

        if (File.Exists(dataTransformedSourcePath))
        {
            if (!overrideJsonFile)
                return;
        }

        // load people from json
        var peopleJson = await FileTransformHelper.TransformJsonFileIntoObject<Person>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "people.json"));

        // load people from yaml
        var peopleYaml = await FileTransformHelper.TransformYamlFileIntoObject<Person>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "people.yml"));

        // merge people from both sources, prioritizing json in case of duplicates based on Id
        var people = peopleJson?.UnionBy(peopleYaml ?? [], p => p.Id).ToList() ?? [];

        // load promotions from csv
        var promotions = await FileTransformHelper.TransformCsvFileIntoObject<Promotion, PromotionCsvMap>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "promotions.csv"));

        // load transactions from xml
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

        // load transfers from csv
        var transfers = await FileTransformHelper.TransformCsvFileIntoObject<Transfer, TransferCsvMap>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Raw", "transfers.csv"));

        // build a phone-to-person lookup for efficient association
        var phoneIndex = people.ToDictionary(p => p.PhoneNumber, p => p, StringComparer.OrdinalIgnoreCase);
        var idIndex = people.ToDictionary(p => p.Id);

        // wire up back-references on promotions
        promotions?.ForEach(pr => pr.Person = phoneIndex.GetValueOrDefault(pr.PhoneNumber)
            ?? people.FirstOrDefault(p => p.Email.Equals(pr.ClientEmail, StringComparison.OrdinalIgnoreCase)));

        // wire up back-references on transactions
        transactions?.ForEach(t => t.Person = phoneIndex.GetValueOrDefault(t.PhoneNumber));

        // wire up back-references on transfers
        transfers?.ForEach(t =>
        {
            t.Sender = idIndex.GetValueOrDefault(t.SenderId);
            t.Recipient = idIndex.GetValueOrDefault(t.RecipientId);
        });

        // associate promotions and transactions with people based on email and phone number
        people.ForEach(p => p.Promotions = promotions?.Where(pr => pr.ClientEmail.Equals(p.Email, StringComparison.OrdinalIgnoreCase) || pr.PhoneNumber.Equals(p.PhoneNumber, StringComparison.OrdinalIgnoreCase)).ToList() ?? []);

        // associate transactions with people based on phone number
        people.ForEach(p => p.Transactions = transactions?.Where(t => t.PhoneNumber.Equals(p.PhoneNumber, StringComparison.OrdinalIgnoreCase)).ToList() ?? []);

        // associate transfers with people based on sender and recipient ids
        people.ForEach(p => p.ReceivedTransfers = transfers?.Where(t => t.RecipientId == p.Id).ToList() ?? []);
        people.ForEach(p => p.SentTransfers = transfers?.Where(t => t.SenderId == p.Id).ToList() ?? []);

        // write all transformed data to a centralized xlsx file
        FileTransformHelper.WriteToJson(dataTransformedSourcePath, people, promotions ?? [], transactions ?? [], transfers ?? []);
    }
}