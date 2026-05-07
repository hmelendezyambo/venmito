using venmito.Constants;

namespace venmito.Helpers;

public static class GlobalHelper
{
    public static string CleanPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return string.Empty;

        // Remove all non-numeric characters
        var cleaned = new string(phoneNumber.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(cleaned) || cleaned.Length == 0)
            return string.Empty;

        // Return null if not exactly 10 digits
        return cleaned.Length == 10 ? cleaned : string.Empty;
    }

    public static string FormatPhoneNumber(string? phoneNumber)
    {
        try
        {
            var cleanedNumber = CleanPhoneNumber(phoneNumber);

            if (string.IsNullOrEmpty(cleanedNumber))
                return string.Empty;

            // Format as (XXX) XXX-XXXX
            return $"({cleanedNumber[..3]}) {cleanedNumber.Substring(3, 3)}-{cleanedNumber.Substring(6)}";
        }
        catch
        {
            return phoneNumber;
        }
    }

    public static string GetExcelFullPath() => Path.Combine(AppContext.BaseDirectory, "..", "..", "..", GlobalConstants.EXCEL_FILE_PATH);
}
