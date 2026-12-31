using Microsoft.EntityFrameworkCore;
using Scheduler.Core.Enums;
using Scheduler.Core.Interfaces;
using Scheduler.Infrastructure.Data;

namespace Scheduler.API.BackgroundServices
{
    public class AppointmentSimulatorService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<AppointmentSimulatorService> _logger;
        private readonly IAppointmentNotifier _appointmentNotifier;

        public AppointmentSimulatorService(IServiceScopeFactory serviceScopeFactory, ILogger<AppointmentSimulatorService> logger, IAppointmentNotifier appointmentNotifier)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _appointmentNotifier = appointmentNotifier;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    try
                    {
                        await SimulateStatusChangeAsync(stoppingToken);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        // log and keep going
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // normal shutdown
            }
        }

        private async Task SimulateStatusChangeAsync(CancellationToken cancellationToken)
        {
            // create scope, get DbContext, pick, change, save, notify

            // create scope
            await using var scope = _serviceScopeFactory.CreateAsyncScope();

            // get DbContext
            var dbContext = scope.ServiceProvider.GetRequiredService<SchedulerDbContext>();

            // pick a random scheduled appointment
            var appointmentToChange = await dbContext.Appointments
                .Where(a => a.Status == AppointmentStatus.Scheduled)
                .OrderBy(a => Guid.NewGuid())
                .FirstOrDefaultAsync(cancellationToken);

            if (appointmentToChange is null)
                return;

            switch (appointmentToChange.Status)
            {
                case AppointmentStatus.Scheduled:
                    appointmentToChange.Status = AppointmentStatus.Completed;
                    break;
                case AppointmentStatus.Completed:
                    appointmentToChange.Status = AppointmentStatus.Cancelled;
                    break;
                case AppointmentStatus.Cancelled:
                    appointmentToChange.Status = AppointmentStatus.NoShow;
                    break;
                case AppointmentStatus.NoShow:
                    appointmentToChange.Status = AppointmentStatus.Scheduled;
                    break;
            }
            await dbContext.SaveChangesAsync(cancellationToken);
            await _appointmentNotifier.AppointmentStatusChangedAsync(appointmentToChange.Id, appointmentToChange.TherapistId, appointmentToChange.Status.ToString(), appointmentToChange.StartDateTime);
        }
    }
}
