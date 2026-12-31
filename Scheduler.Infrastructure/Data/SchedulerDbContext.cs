using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Scheduler.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.Infrastructure.Data
{
    public class SchedulerDbContext: DbContext
    {
        public SchedulerDbContext(DbContextOptions<SchedulerDbContext> dbContextOptions) : base(dbContextOptions) {}

        public DbSet<Therapist> Therapists => Set<Therapist>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Reminder> Reminders => Set<Reminder>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchedulerDbContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // All DateTime values are stored as UTC. datetime2 does not keep DateTime.Kind,
            // so mark values as UTC when they are read back. DateTime? uses the same converter.
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
        }

        private sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
        {
            public UtcDateTimeConverter()
                : base(
                    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
            {
            }
        }
    }
}
