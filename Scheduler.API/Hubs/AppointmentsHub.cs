using Microsoft.AspNetCore.SignalR;

namespace Scheduler.API.Hubs
{
    public class AppointmentsHub : Hub
    {
        public string Ping()
        {
            return "Pong";
        }

        public string Echo(string message)
        {
            return $"Hub response - Echo: {message}";
        }
    }
}
