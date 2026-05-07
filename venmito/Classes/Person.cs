using System.Text.Json.Serialization;
using venmito.Converters;
using static venmito.Enumerations.Enumerations;

namespace venmito.Classes;

public class Person
{
    [JsonPropertyName("id")]
    [JsonConverter(typeof(StringToIntConverter))]
    public int Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; }

    [JsonPropertyName("last_name")]
    public string LastName { get; set; }

    [JsonPropertyName("telephone")]
    [JsonConverter(typeof(PhoneNumberConverter))]
    public string PhoneNumber { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }

    [JsonPropertyName("devices")]
    [JsonConverter(typeof(StringToDevicesListConverter))]
    public List<Devices> Devices { get; set; }

    [JsonPropertyName("location")]
    [JsonConverter(typeof(LocationConverter))]
    public (string City, string Country) Location { get; set; }

    public string City => Location.City;
    public string Country => Location.Country;

    [JsonPropertyName("dob")]
    [JsonConverter(typeof(StringToDateTimeConverter))]
    public DateTime DateOfBirth { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public List<Promotion> Promotions { get; set; }
    public List<Transaction> Transactions { get; set; }
    public List<Transfer> ReceivedTransfers { get; set; }
    public List<Transfer> SentTransfers { get; set; }
}