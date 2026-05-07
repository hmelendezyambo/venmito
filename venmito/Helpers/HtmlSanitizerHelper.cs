using Ganss.Xss;
using System.Reflection;
using venmito.Atrributes;
using venmito.Interfaces;

namespace venmito.Helpers;

public sealed class HtmlSanitizerHelper : IHtmlSanitizerHelper
{
    private readonly IHtmlSanitizer _sanitizer;

    public HtmlSanitizerHelper(IHtmlSanitizer sanitizer)
    {
        _sanitizer = sanitizer;
    }

    public T SanitizeModel<T>(T model) where T : class
    {
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var property in properties)
        {
            var sanitizeAttr = property.GetCustomAttribute<SanitizeAttribute>();
            if (sanitizeAttr == null) continue;

            var value = property.GetValue(model);
            if (value == null) continue;

            object sanitizedValue;
            if (value is string stringValue)
            {
                sanitizedValue = Sanitize(stringValue);
            }
            else if (value is List<string> stringList)
            {
                sanitizedValue = Sanitize(stringList);
            }
            else if (value is List<int> intList)
            {
                sanitizedValue = Sanitize(intList);
            }
            else if (value is int intValue)
            {
                sanitizedValue = Sanitize(intValue);
            }
            else if (value is decimal decimalValue)
            {
                sanitizedValue = Sanitize(decimalValue);
            }
            else if (value is DateTime dateValue)
            {
                sanitizedValue = Sanitize(dateValue, sanitizeAttr.ConvertToUtc);
            }
            else if (value is TimeSpan timeSpanValue)
            {
                sanitizedValue = Sanitize(timeSpanValue);
            }
            else if (value is bool boolValue)
            {
                sanitizedValue = Sanitize(boolValue);
            }
            else
            {
                continue;
            }

            property.SetValue(model, sanitizedValue);
        }

        return model;
    }

    public string Sanitize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        // Sanitize HTML using HtmlSanitizer
        string sanitized = _sanitizer.Sanitize(input);
        return sanitized;
    }

    public List<string> Sanitize(List<string> input)
    {
        if (input == null || input.Count <= 0)
            return input;

        return Sanitize(string.Join(",", input)).Split(',', StringSplitOptions.None).ToList();
    }

    public List<int> Sanitize(List<int> input)
    {
        if (input == null || input.Count <= 0)
            return input;

        return Sanitize(string.Join(",", input)).Split(',', StringSplitOptions.None).Select(int.Parse).ToList();
    }

    public int Sanitize(int input)
    {
        if (input == null)
            return input;

        return Convert.ToInt32(Sanitize(input.ToString()));
    }

    public decimal Sanitize(decimal input)
    {
        if (input == null)
            return input;

        return Convert.ToDecimal(Sanitize(input.ToString()));
    }

    public DateTime Sanitize(DateTime input, bool convertToUtc = true)
    {
        if (input == null)
            return input;

        if (convertToUtc)
        {
            return Convert.ToDateTime(Sanitize(input.ToString())).ToUniversalTime();
        }

        return Convert.ToDateTime(Sanitize(input.ToString()));
    }

    public TimeSpan Sanitize(TimeSpan input)
    {
        if (input == null)
            return input;

        return TimeSpan.Parse(Sanitize(input.ToString()));
    }

    public bool Sanitize(bool input)
    {
        if (input == null)
            return input;

        return Convert.ToBoolean(Sanitize(input.ToString()));
    }
}