namespace VentusTechExam.Application.Common.Models;

public class PendingTaskReport
{
    public string Usuario { get; init; } = string.Empty;
    public int TotalPendientes { get; init; }
    public int TotalVencidas { get; init; }
}
