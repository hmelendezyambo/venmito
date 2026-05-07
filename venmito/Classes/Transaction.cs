using System.Text.Json.Serialization;

namespace venmito.Classes;

public class Transaction
{
    public int Id { get; set; }
    public List<Item> Items { get; set; }
    public string PhoneNumber { get; set; }
    public string StoreName { get; set; }
    public DateTime Date { get; set; }

    [JsonIgnore]
    public Person Person { get; set; }
}

public class Item
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public decimal PricePerItem { get; set; }
    public int Quantity { get; set; }
}