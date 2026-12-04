namespace Workforce.Api.Services;

public interface IEmployeeReportService
{
    Task<string> GetStaffingReportAsync(CancellationToken ct);
}

// Pretends to run a slow report (5 seconds), like a heavy database query.
public class EmployeeReportService(ILogger<EmployeeReportService> logger) : IEmployeeReportService   // ← the class line
{
    public async Task<string> GetStaffingReportAsync(CancellationToken ct)                      // ← the method, INSIDE the class
    {
        logger.LogInformation("Staffing report started");
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Staffing report cancelled: the client left");
            throw;
        }
        logger.LogInformation("Staffing report finished");
        return "Staffing report: 23 models, 45 days";
    }
}