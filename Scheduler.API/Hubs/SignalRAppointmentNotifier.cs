using Microsoft.AspNetCore.SignalR;
using Scheduler.Contracts;
using Scheduler.Contracts.Messages;
using Scheduler.Core.Enums;
using Scheduler.Core.Interfaces;

namespace Scheduler.API.Hubs
{
    public class SignalRAppointmentNotifier : IAppointmentNotifier
    {
        private readonly IHubContext<AppointmentsHub, IAppointmentClient> _hubContext;

        public SignalRAppointmentNotifier(IHubContext<AppointmentsHub, IAppointmentClient> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task AppointmentStatusChangedAsync(int appointmentId, int therapistId, AppointmentStatus status, DateTime startUtc)
        {
            return _hubContext.Clients
                .Group(GroupNames.Therapist(therapistId))
                .AppointmentUpdated(new AppointmentStatusChange(appointmentId, therapistId, status.ToString(), startUtc));
        }
    }
}
