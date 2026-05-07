using venmito.Classes;
using venmito.Helpers;
using venmito.Interfaces;

namespace venmito.Services;

public class JsonService : IJsonService
{
    private readonly Lazy<(List<Person> People, List<Promotion> Promotions, List<Transaction> Transactions, List<Transfer> Transfers)> _data =
       new(() => JsonHelper.ReadAll());

    public List<Person> GetPeople() => _data.Value.People;
    public List<Promotion> GetPromotions() => _data.Value.Promotions;
    public List<Transaction> GetTransactions() => _data.Value.Transactions;
    public List<Transfer> GetTransfers() => _data.Value.Transfers;
}