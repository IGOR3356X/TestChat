using Microsoft.AspNetCore.SignalR;

namespace ChatTgSosat.SignalR;

public class SignalRClass:Hub
{
    private static readonly Dictionary<string, string> _users = new();
    
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message, DateTime.Now);
    }
    
    public override async Task OnConnectedAsync()
    {
        // Можно добавить логику при подключении
        await base.OnConnectedAsync();
    }
    
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Логика при отключении
        await base.OnDisconnectedAsync(exception);
    }
}