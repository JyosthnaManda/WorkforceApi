using Microsoft.AspNetCore.Mvc;

namespace Workforce.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    // GET api/employees/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Employee ID must be positive");                 // → 400

        if (id == 999)
            throw new InvalidOperationException("Database connection failed (simulated)"); // → 500

        return Ok(new { Id = id, Name = "Asha", Dept = "IT" });                           // → 200
    }
}