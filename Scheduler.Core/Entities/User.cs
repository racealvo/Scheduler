using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public int RoleId { get; set; }   // Role ID of the user, e.g. "Admin", "Therapist", "Customer"
        public int? CustomerId { get; set; }   // Customer ID of the user, if applicable
    }
}
