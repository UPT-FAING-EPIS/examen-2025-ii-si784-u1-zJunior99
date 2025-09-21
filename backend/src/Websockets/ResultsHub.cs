using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ApuestasDeportivasApp.Websockets
{
    public class ResultsHub : Hub
    {
        public async Task SendResult(string eventId, string result)
        {
            await Clients.All.SendAsync("ReceiveResult", eventId, result);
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