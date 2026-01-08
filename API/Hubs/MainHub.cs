using Microsoft.AspNetCore.SignalR;

namespace AquaFlow.API
{
    public class MainHub : Hub
    {
        
        public async Task BroadcastData(string id, string value)
        {
            await Clients.All.SendAsync("UpdateSensor", id, value);
        }
    }
}