var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPost("/speech", (SpeechText request) =>
{
    var text = request.Text?.Trim();
    if (string.IsNullOrEmpty(text) || text.Length > 4000 ||
        request.Language is not ("tr-TR" or "en-US"))
        return Results.BadRequest();
    return Results.Ok(new SpeechText(text, request.Language));
});
app.Run();

record SpeechText(string? Text, string Language);
