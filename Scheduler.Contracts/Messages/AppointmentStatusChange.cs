using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Contracts.Messages
{
    public record AppointmentStatusChange(int AppointmentId, int TherapistId, string Status, DateTime StartUtc);
}
