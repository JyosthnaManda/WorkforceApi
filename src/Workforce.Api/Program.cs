using Workforce.Api.ErrorHandling;   
using Workforce.Api.Middleware;     
using Workforce.Api.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Logging.AddSimpleConsole(o => o.IncludeScopes = true);   // shows the CorrelationId in console logs

builder.Services.AddScoped<IEmployeeReportService, EmployeeReportService>();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();   // 1st: gives every request its ID
app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();                      // 2nd: catches errors (logs then include the ID)

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
