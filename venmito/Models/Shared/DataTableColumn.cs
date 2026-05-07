namespace venmito.Models.Shared;

public class DataTableColumn
{
    public string Key { get; set; }
    public string Label { get; set; }
    public bool Sortable { get; set; } = true;
}