using CsvHelper.Configuration;
using venmito.Classes;

namespace venmito.Converters;

public class PromotionCsvMap : ClassMap<Promotion>
{
    public PromotionCsvMap()
    {
        Map(p => p.Id).Name("id");
        Map(p => p.ClientEmail).Name("client_email").Default(string.Empty);
        Map(p => p.PhoneNumber).Name("telephone")
            .Convert(r => r.Row.GetField("telephone")?.Replace("-", "") ?? string.Empty);
        Map(p => p.Brand).Name("promotion");
        Map(p => p.Responded).Name("responded")
            .Convert(r => r.Row.GetField("responded")?.Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase) ?? false);
        Map(p => p.Date).Name("promotion_date")
            .Convert(r =>
            {
                var val = r.Row.GetField("promotion_date");
                return DateTime.TryParse(val, out var d) ? d : (DateTime?)null;
            });
    }
}