var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Message = "Call GET /api/time/now for the current date and time."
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

app.Run();

internal sealed record TimeResponse(
    string Weekday,
    string Date,
    string Time,
    string Timestamp);
