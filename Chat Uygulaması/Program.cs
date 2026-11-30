using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHub<ChatHub>("/chat");
app.Run();

sealed class ChatHub : Hub
{
    private const string Room = "Genel";
    private const string Nickname = "Nickname";

    public async Task Join(string nickname)
    {
        nickname = nickname.Trim();
        if (nickname.Length is < 1 or > 24) throw new HubException("Geçersiz kullanıcı adı.");
        if (Context.Items.ContainsKey(Nickname)) throw new HubException("Zaten bağlısınız.");
        Context.Items[Nickname] = nickname;
        await Groups.AddToGroupAsync(Context.ConnectionId, Room);
    }

    public Task Send(string message)
    {
        if (!Context.Items.TryGetValue(Nickname, out var nickname))
            throw new HubException("Önce odaya katılın.");

        message = message.Trim();
        if (message.Length is < 1 or > 400) throw new HubException("Geçersiz mesaj uzunluğu.");
        return Clients.Group(Room).SendAsync("Message", nickname, message, DateTimeOffset.UtcNow);
    }
}
