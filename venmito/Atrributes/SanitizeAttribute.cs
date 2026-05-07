namespace venmito.Atrributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class SanitizeAttribute : Attribute
{
    public bool ConvertToUtc { get; set; } = true;

    public SanitizeAttribute(bool convertToUtc = true)
    {
        ConvertToUtc = convertToUtc;
    }
}