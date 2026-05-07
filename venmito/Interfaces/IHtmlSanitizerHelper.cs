namespace venmito.Interfaces;

public interface IHtmlSanitizerHelper
{
    bool Sanitize(bool input);
    DateTime Sanitize(DateTime input, bool convertToUtc = true);
    decimal Sanitize(decimal input);
    int Sanitize(int input);
    List<int> Sanitize(List<int> input);
    List<string> Sanitize(List<string> input);
    string Sanitize(string input);
    TimeSpan Sanitize(TimeSpan input);
    T SanitizeModel<T>(T model) where T : class;
}