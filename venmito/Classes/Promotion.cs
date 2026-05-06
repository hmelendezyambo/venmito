namespace venmito.Classes;

public class Promotion
{
    public int Id { get; set; }
    public string ClientEmail { get; set; }
    public string PhoneNumber { get; set; }
    public string Brand { get; set; }
    public bool Responded { get; set; }
    public DateTime? Date { get; set; }
}