using Scheduler.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Interfaces
{
    public interface IAppointmentNotifier
    {
        Task AppointmentStatusChangedAsync(int appointmentId, int therapistId, AppointmentStatus status, DateTime startUtc);
    }
}
