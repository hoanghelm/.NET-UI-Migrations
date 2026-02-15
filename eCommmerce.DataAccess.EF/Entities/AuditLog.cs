namespace eCommmerce.DataAccess.EF.Entities;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? IPAddress { get; set; }
    public string? Browser { get; set; }
    public string? UserAgent { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public int ResponseStatusCode { get; set; }
    public long ExecutionTimeMs { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
