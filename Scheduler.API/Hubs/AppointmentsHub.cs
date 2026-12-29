using Microsoft.AspNetCore.SignalR;
using Scheduler.Contracts;

namespace Scheduler.API.Hubs
{
    public class AppointmentsHub : Hub<IAppointmentClient>, IAppointmentsHub
    {
        public Task<string> Ping()
        {
            return Task.FromResult("Pong");
        }

        public Task<string> Echo(string message)
        {
            return Task.FromResult($"Hub response - Echo: {message}");
        }
    }
}
