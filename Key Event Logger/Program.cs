var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/event", (KeyEvent key) =>
{
    if (key.Kind is not ("keydown" or "keyup") ||
        string.IsNullOrWhiteSpace(key.Code) || key.Code.Length > 40)
        return Results.BadRequest();

    return Results.Ok(new RecordedKeyEvent(key.Kind, key.Code, key.Repeat, DateTimeOffset.UtcNow));
});
app.Run();

record KeyEvent(string Kind, string Code, bool Repeat);
record RecordedKeyEvent(string Kind, string Code, bool Repeat, DateTimeOffset At);
