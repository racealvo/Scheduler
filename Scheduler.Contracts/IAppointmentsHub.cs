using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Contracts
{
    public interface IAppointmentsHub
    {
        Task<string> Ping();
        Task<string> Echo(string message);

        Task SubscribeToTherapist(int therapistId);
    }
}
