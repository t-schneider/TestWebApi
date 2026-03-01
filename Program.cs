using Hangfire;
using Hangfire.Console;
using Hangfire.MemoryStorage;
using Hangfire.Server;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddHangfire(config => config
    .UseConsole()
    .UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddTransient<DemoJobs>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Message = "Call GET /api/time/now for the current date and time.",
    HangfireDashboard = "/hangfire",
    EnqueueExampleJob = "POST /jobs/demo"
}));

app.MapGet("/api/time/now", () =>
{
    var now = DateTimeOffset.Now;

    return Results.Ok(new TimeResponse(
        now.ToString("dddd"),
        now.ToString("yyyy-MM-dd"),
        now.ToString("HH:mm:ss"),
        now.ToString("O")));
})
.WithName("GetCurrentDateTime");

app.MapPost("/jobs/demo", () =>
{
    var jobId = BackgroundJob.Enqueue<DemoJobs>(job => job.TenSeconds(null!));

    return Results.Accepted($"/api/jobs/{jobId}", new JobEnqueueResponse(
        jobId,
        "Demo job queued."));
})
.WithName("EnqueueDemoJob");

app.UseHangfireDashboard("/hangfire");

app.Run();

internal sealed record TimeResponse(
    string Weekday,
    string Date,
    string Time,
    string Timestamp);

internal sealed record JobEnqueueResponse(
    string JobId,
    string Message);

internal sealed class DemoJobs
{
    [JobDisplayName("jobs/TenSeconds")]
    public async Task TenSeconds(PerformContext context)
    {
        for (var second = 1; second <= 10; second++)
        {
            context.WriteLine(ConsoleTextColor.Cyan, "{0}", DateTimeOffset.Now.ToString("HH:mm:ss"));
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        context.WriteLine(ConsoleTextColor.Green, "Jobs done.");
    }
}
