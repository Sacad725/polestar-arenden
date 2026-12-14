namespace PolestarArenden.Domain.Entities;

// En händelse i ärendets historik. Händelser läggs bara till, de ändras aldrig.
public class CaseEvent
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public EventType EventType { get; set; }
    public CaseStatus? FromStatus { get; set; }
    public CaseStatus ToStatus { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
