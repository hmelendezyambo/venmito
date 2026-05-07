namespace venmito.Models.Shared;

public class FilterModel
{
    public string FilterSetId { get; set; }
    public List<FilterField> Fields { get; set; } = new();
    public string ApplyButtonLabel { get; set; }
    public string ClearButtonLabel { get; set; }
}

public class FilterField
{
    public string Id { get; set; }
    public string Label { get; set; }
    public string ParamName { get; set; }
    public FilterFieldType Type { get; set; }
    public string Placeholder { get; set; }
    public object DefaultValue { get; set; }
    public Dictionary<string, string> Options { get; set; } // For select/radio
}

public enum FilterFieldType
{
    Text,
    Number,
    Date,
    DateRange,
    Boolean,
    Select,
    MultiSelect,
    NumberRange  // For price ranges and other numeric ranges
}