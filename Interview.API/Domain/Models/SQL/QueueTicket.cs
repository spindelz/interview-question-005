namespace Domain.Models.SQL;

public class QueueTicket
{
    public int Id { get; set; }
    public int CurrentIndex { get; set; }
    public string QueueNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
