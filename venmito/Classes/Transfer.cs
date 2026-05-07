namespace venmito.Classes;

public class Transfer
{
    public int SenderId { get; set; }
    public int RecipientId { get; set; }
    public decimal Amount { get; set; }
    public DateTime? Date { get; set; }
    public bool IsTransferValid => SenderId != 0;
}