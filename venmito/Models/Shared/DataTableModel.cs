namespace venmito.Models.Shared;

public class DataTableModel
{
    public string TableId { get; set; }
    public string TableClass { get; set; }
    public List<DataTableColumn> Columns { get; set; }
    public string NoResultsMessage { get; set; }
    public string FetchUrl { get; set; }
    public int RowsPerPage { get; set; } = 10;
}