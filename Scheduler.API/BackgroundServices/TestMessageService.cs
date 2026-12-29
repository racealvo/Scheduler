using Microsoft.AspNetCore.SignalR;
using Scheduler.API.Hubs;

namespace Scheduler.API.BackgroundServices
{
    public class TestMessageService : BackgroundService
    {
        private readonly IHubContext<AppointmentsHub> _hubContext;

        // constructor: inject IHubContext<AppointmentsHub> here
        public TestMessageService(IHubContext<AppointmentsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", $"Hello, clients! at {DateTime.Now:T}", stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Ignore the exception if the operation was canceled
            }
        }
    }
}
