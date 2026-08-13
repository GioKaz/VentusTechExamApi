namespace VentusTechExam.Infrastructure.Persistence.Models;

public class TaskStatusAudit
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public int? OldStatus { get; set; }
    public int NewStatus { get; set; }
    public DateTime ChangedAt { get; set; }
    public string? ChangedBy { get; set; }
}
