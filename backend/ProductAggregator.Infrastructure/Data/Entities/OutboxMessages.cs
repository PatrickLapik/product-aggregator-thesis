using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("OutboxMessages")]
public class OutboxMessagesEF
{
    public Guid Id { get; set; }
    public string Type { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTime OccuredOn { get; set; }
    public DateTime? SuccessfullyProcessedOn { get; set; }
    public DateTime? NextRetryAttemptOn { get; set; }
    public string? Error { get; set; }
    public int RetryCount { get; set; } = 0;
}
