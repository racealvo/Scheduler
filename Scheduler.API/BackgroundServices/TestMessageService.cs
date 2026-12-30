using Microsoft.AspNetCore.SignalR;
using Scheduler.API.Hubs;
using Scheduler.Contracts;

namespace Scheduler.API.BackgroundServices
{
    public class TestMessageService : BackgroundService
    {
        public int TestTherapistId { get; private set; } = 1;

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
                    TestTherapistId = TestTherapistId == 1 ? 2 : 1; // Toggle between 1 and 2 for testing
                    await _hubContext.Clients.Group(GroupNames.Therapist(TestTherapistId)).ReceiveMessage($"Hello, clients! at {DateTime.Now:T}");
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
