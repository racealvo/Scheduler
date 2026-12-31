using Scheduler.Contracts.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Contracts
{
    public interface IAppointmentClient
    {
        Task ReceiveMessage(string message);
        Task AppointmentUpdated(AppointmentStatusChange change);
    }
}
