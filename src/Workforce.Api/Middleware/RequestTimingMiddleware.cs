using System.Diagnostics;
using System.Reflection.Metadata;

namespace Workforce.Api.Middleware
{
    public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        private const int SlowRequestMs = 1000;

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Response-Time-ms"] = stopwatch.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });

            try
            {
                await next(context);
            }
            finally
            {
                stopwatch.Stop();
                var ms = stopwatch.ElapsedMilliseconds;

                if (ms > SlowRequestMs)
                    logger.LogWarning("SLOW {Method} {Path} → {StatusCode} in {ElapsedMs} ms",
                        context.Request.Method, context.Request.Path, context.Response.StatusCode, ms);
                else
                    logger.LogInformation("{Method} {Path} → {StatusCode} in {ElapsedMs} ms",
                        context.Request.Method, context.Request.Path, context.Response.StatusCode, ms);
            }
        }
    }
}
