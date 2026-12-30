using Microsoft.AspNetCore.SignalR;
using Scheduler.Contracts;

namespace Scheduler.API.Hubs
{
    public class AppointmentsHub : Hub<IAppointmentClient>, IAppointmentsHub
    {
        private readonly ILogger<AppointmentsHub> _logger;

        public AppointmentsHub(ILogger<AppointmentsHub> logger) => _logger = logger;

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
        public Task<string> Ping()
        {
            return Task.FromResult("Pong");
        }

        public Task<string> Echo(string message)
        {
            return Task.FromResult($"Hub response - Echo: {message}");
        }

        public Task SubscribeToTherapist(int therapistId)
        {
            return Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Therapist(therapistId));
        }
    }
}
