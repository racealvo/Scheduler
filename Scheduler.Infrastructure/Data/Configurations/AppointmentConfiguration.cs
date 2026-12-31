using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scheduler.Core.Entities;

namespace Scheduler.Infrastructure.Data.Configurations
{
    internal class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            // Block deleting a customer or therapist who still has appointments.
            builder.HasOne(a => a.Customer)
                .WithMany()
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Therapist)
                .WithMany()
                .HasForeignKey(a => a.TherapistId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasOne(a => a.BookedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
