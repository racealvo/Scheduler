using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Entities
{
    public class ReminderType
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";   // e.g. "Info14Day", "Confirm7Day", "FinalDay"
        public int Channel { get; set; }   // e.g. 1 = Email, 2 = SMS, 3 = Phone Call
        public int Status { get; set; }    // e.g. 1 = Pending, 2 = Sent, 3 = Failed
        public DateTime ScheduledAt { get; set; }   // Date and time when the reminder is scheduled to be sent
        public DateTime? SentAt { get; set; }   // Date and time when the reminder was sent
    }
}
