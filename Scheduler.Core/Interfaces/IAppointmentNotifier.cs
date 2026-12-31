using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Interfaces
{
    public interface IAppointmentNotifier
    {
        Task AppointmentStatusChangedAsync(int appointmentId, int therapistId, string status, DateTime startUtc);
    }
}
