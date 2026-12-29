using Microsoft.AspNetCore.SignalR;
using Scheduler.API.Hubs;
using Scheduler.Contracts;

namespace Scheduler.API.BackgroundServices
{
    public class TestMessageService : BackgroundService
    {
        private readonly IHubContext<AppointmentsHub, IAppointmentClient> _hubContext;
        private readonly ILogger<TestMessageService> _logger;

        public TestMessageService(IHubContext<AppointmentsHub, IAppointmentClient> hubContext,
                                  ILogger<TestMessageService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
//                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", $"Hello, clients! at {DateTime.Now:T}", stoppingToken);
                    await _hubContext.Clients.All.ReceiveMessage($"Hello, clients! at {DateTime.Now:T}");
                }
            }
            catch (OperationCanceledException ex)
            {
                // Ignore the exception if the operation was canceled
                _logger.LogError("TestMessageService was canceled: {Message}", ex.Message);
            }
        }
    }
}
