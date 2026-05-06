using venmito.Classes;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using static venmito.Enumerations.Enumerations;

namespace venmito.Converters;

public class PersonYamlConverter : IYamlTypeConverter
{
    public bool Accepts(Type type) => type == typeof(Person);

    public object ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
    {
        var fields = (Dictionary<object, object>)rootDeserializer(typeof(Dictionary<object, object>))!;

        var name = fields.GetValueOrDefault("name")?.ToString()?.Split(' ', 2) ?? [];
        var cityRaw = fields.GetValueOrDefault("city")?.ToString()?.Split(',', 2) ?? [];

        var devices = new List<Devices>();
        if (fields.GetValueOrDefault("Android")?.ToString() == "1") devices.Add(Devices.Android);
        if (fields.GetValueOrDefault("Iphone")?.ToString() == "1") devices.Add(Devices.iPhone);
        if (fields.GetValueOrDefault("Desktop")?.ToString() == "1") devices.Add(Devices.Desktop);

        DateTime.TryParseExact(
            fields.GetValueOrDefault("dob")?.ToString(),
            ["MMMM dd, yyyy", "MM/dd/yyyy"],
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out var dob);

        return new Person
        {
            Id = int.TryParse(fields.GetValueOrDefault("id")?.ToString(), out var id) ? id : 0,
            FirstName = name.ElementAtOrDefault(0) ?? string.Empty,
            LastName = name.ElementAtOrDefault(1) ?? string.Empty,
            PhoneNumber = fields.GetValueOrDefault("phone")?.ToString()?.Replace("-", "") ?? string.Empty,
            Email = fields.GetValueOrDefault("email")?.ToString() ?? string.Empty,
            Location = (cityRaw.ElementAtOrDefault(0)?.Trim() ?? string.Empty,
                        cityRaw.ElementAtOrDefault(1)?.Trim() ?? string.Empty),
            DateOfBirth = dob,
            Devices = devices
        };
    }

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}