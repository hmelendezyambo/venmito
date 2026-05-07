using CsvHelper.Configuration;
using venmito.Classes;

namespace venmito.Converters;

public class TransferCsvMap : ClassMap<Transfer>
{
    public TransferCsvMap()
    {
        Map(t => t.SenderId).Name("sender_id")
            .Convert(r => int.TryParse(r.Row.GetField("sender_id"), out var id) ? id : 0);
        Map(t => t.RecipientId).Name("recipient_id")
            .Convert(r => int.TryParse(r.Row.GetField("recipient_id"), out var id) ? id : 0);
        Map(t => t.Amount).Name("amount")
            .Convert(r => decimal.TryParse(r.Row.GetField("amount"), out var amount) ? amount : 0);
        Map(t => t.Date).Name("date")
            .Convert(r => DateTime.TryParse(r.Row.GetField("date"), out var date) ? date : (DateTime?)null);
    }
}