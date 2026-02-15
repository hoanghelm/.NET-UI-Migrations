namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IAuditService
{
    Task LogRequestAsync(string? ipAddress, string? browser, string? userAgent, string url, string method, Guid? userId, int statusCode, long executionTimeMs);
}
