using ClosedXML.Excel;

namespace venmito.Helpers;

public static class ExcelHelper
{
    public static List<T> ReadSheet<T>(string sheetName) where T : new()
    {
        var filePath = GlobalHelper.GetExcelFullPath();

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Excel file not found at path: {filePath}");

        using var workbook = new XLWorkbook(filePath);

        if (!workbook.TryGetWorksheet(sheetName, out var worksheet))
            throw new ArgumentException($"Sheet '{sheetName}' not found in workbook.");

        var results = new List<T>();
        var properties = typeof(T).GetProperties();

        var headerRow = worksheet.Row(1);
        var headers = headerRow.Cells()
            .Select(c => (Index: c.Address.ColumnNumber, Name: c.GetString().Trim()))
            .ToList();

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            var instance = new T();

            foreach (var header in headers)
            {
                var prop = properties.FirstOrDefault(p =>
                    string.Equals(p.Name, header.Name, StringComparison.OrdinalIgnoreCase));

                if (prop is null) continue;

                var cell = row.Cell(header.Index);
                var rawValue = cell.GetString();

                try
                {
                    var converted = Convert.ChangeType(rawValue, prop.PropertyType);
                    prop.SetValue(instance, converted);
                }
                catch
                {
                    // Leave property as default if conversion fails
                }
            }

            results.Add(instance);
        }

        return results;
    }
}