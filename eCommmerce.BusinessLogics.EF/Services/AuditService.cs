using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Services;

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogRequestAsync(string? ipAddress, string? browser, string? userAgent, string url, string method, Guid? userId, int statusCode, long executionTimeMs)
    {
        var log = new AuditLog
        {
            IPAddress = ipAddress,
            Browser = browser,
            UserAgent = userAgent,
            Url = url,
            Method = method,
            UserId = userId,
            ResponseStatusCode = statusCode,
            ExecutionTimeMs = executionTimeMs
        };

        await _unitOfWork.AuditLogs.LogAsync(log);
    }
}
