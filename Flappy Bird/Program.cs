using System.Net.WebSockets;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseWebSockets();
app.MapGet("/game", async (HttpContext context) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    var round = new FlightRound();
    var buffer = new byte[8];
    var cancellation = context.RequestAborted;
    try
    {
        await SendState();
        while (socket.State == WebSocketState.Open)
        {
            var message = await socket.ReceiveAsync(buffer.AsMemory(), cancellation);
            if (message.MessageType == WebSocketMessageType.Close)
            {
                await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, cancellation);
                break;
            }

            if (!message.EndOfMessage || message.Count != 1)
            {
                await socket.CloseAsync(WebSocketCloseStatus.InvalidPayloadData, null, cancellation);
                break;
            }

            round.Step(buffer[0] == (byte)'1');
            await SendState();
        }
    }
    catch (WebSocketException) { }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }

    Task SendState() => socket.SendAsync(
        JsonSerializer.SerializeToUtf8Bytes(round), WebSocketMessageType.Text, true, cancellation);
});
app.Run();

sealed class FlightRound
{
    private const int BirdX = 140;
    private const int Radius = 13;
    private const int GateWidth = 34;
    private const int HalfGap = 77;
    private double velocity;
    private int frame;

    public double Y { get; private set; } = 180;
    public int Score { get; private set; }
    public string Status { get; private set; } = "Hazır";
    public List<Gate> Gates { get; } = [];

    public void Step(bool flap)
    {
        if (Status != "Uçuşta")
        {
            if (!flap) return;
            Y = 180;
            velocity = 0;
            Score = 0;
            frame = 0;
            Gates.Clear();
            Status = "Uçuşta";
        }

        velocity = flap ? -7.5 : velocity + 0.42;
        Y += velocity;
        if (frame++ % 90 == 0) Gates.Add(new Gate { Gap = Random.Shared.Next(108, 253) });
        foreach (var gate in Gates)
        {
            gate.X -= 4;
            if (gate.X < BirdX + Radius && gate.X + GateWidth > BirdX - Radius &&
                (Y - Radius < gate.Gap - HalfGap || Y + Radius > gate.Gap + HalfGap))
                Status = "Tur bitti";
            if (!gate.Passed && gate.X + GateWidth < BirdX - Radius)
            {
                gate.Passed = true;
                Score++;
            }
        }
        Gates.RemoveAll(gate => gate.X + GateWidth < 0);
        if (Y < Radius || Y > 360 - Radius) Status = "Tur bitti";
    }
}

sealed class Gate
{
    public int X { get; set; } = 760;
    public int Gap { get; init; }
    public bool Passed { get; set; }
}
