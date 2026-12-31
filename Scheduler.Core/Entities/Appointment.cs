using System;
using System.Collections.Generic;
using System.Text;
using Scheduler.Core.Enums;

namespace Scheduler.Core.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public int TherapistId { get; set; }
        public Therapist Therapist { get; set; } = null!;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public User BookedBy { get; set; } = null!;   // User ID of the person who booked the appointment
    }
}
