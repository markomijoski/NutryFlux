using NutryFlux.Domain.Common;

namespace NutryFlux.Domain.Models.Logs;

public class EtlSyncLog : BaseEntity
{
    public string JobName { get; set; } = default!;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}