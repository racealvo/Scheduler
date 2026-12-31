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
                        _logger.LogError(ex, "Error occurred while simulating appointment status change.");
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

            await using var scope = _serviceScopeFactory.CreateAsyncScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<SchedulerDbContext>();

            // pick a random scheduled appointment
            var appointmentToChange = await dbContext.Appointments
                .OrderBy(a => Guid.NewGuid())
                .FirstOrDefaultAsync(cancellationToken);

            if (appointmentToChange is null)
                return;

            var oldStatus = appointmentToChange.Status;

            appointmentToChange.Status = oldStatus switch
            {
                AppointmentStatus.Scheduled => AppointmentStatus.Completed,
                AppointmentStatus.Completed => AppointmentStatus.Cancelled,
                AppointmentStatus.Cancelled => AppointmentStatus.NoShow,
                AppointmentStatus.NoShow    => AppointmentStatus.Scheduled,
                                          _ => AppointmentStatus.Scheduled
            };

            await dbContext.SaveChangesAsync(cancellationToken);
            await _appointmentNotifier.AppointmentStatusChangedAsync(appointmentToChange.Id, appointmentToChange.TherapistId, appointmentToChange.Status, appointmentToChange.StartDateTime);

            _logger.LogInformation("Appointment {AppointmentId} (therapist {TherapistId}): {OldStatus} → {NewStatus}",
                appointmentToChange.Id, appointmentToChange.TherapistId, oldStatus, appointmentToChange.Status);
        }
    }
}
