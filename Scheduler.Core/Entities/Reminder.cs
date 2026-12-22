using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Entities
{
    public class Reminder
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
    }
}
