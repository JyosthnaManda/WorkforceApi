using Microsoft.AspNetCore.Mvc;
using Workforce.Api.Services;                                         // NEW

namespace Workforce.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeReportService reportService) : ControllerBase   // CHANGED: receives the service
{
    // GET api/employees/{id}   (unchanged)
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Employee ID must be positive");

        if (id == 999)
            throw new InvalidOperationException("Database connection failed (simulated)");

        return Ok(new { Id = id, Name = "Asha", Dept = "IT" });
    }

    // GET api/employees/report   (NEW)
    [HttpGet("report")]
    public async Task<IActionResult> GetReport(CancellationToken ct)
    {
        var report = await reportService.GetStaffingReportAsync(ct);
        return Ok(report);
    }
}