using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ApuestasDeportivasApp.backend.src.Websockets
{
    public class OddsHub : Hub
    {
        public async Task SendOddsUpdate(string eventId, decimal newOdds)
        {
            await Clients.All.SendAsync("ReceiveOddsUpdate", eventId, newOdds);
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(System.Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}