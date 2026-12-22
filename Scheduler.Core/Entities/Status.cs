using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Entities
{
    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";   // e.g. "Scheduled", "Completed", "Cancelled", "No Show"
    }
}
