using Microsoft.EntityFrameworkCore;
using Scheduler.Core.Entities;
using static Scheduler.Core.Entities.PhoneNumber;

namespace Scheduler.Infrastructure.Data
{
    // Development sample data. Each table is only seeded when it is empty,
    // so running this on every startup is safe.
    public static class SchedulerSeeder
    {
        private const string Scheduled = "Scheduled";
        private const string Completed = "Completed";
        private const string Cancelled = "Cancelled";

        // The EF tools (dotnet ef database update) call the synchronous UseSeeding hook.
        public static void Seed(DbContext db) =>
            SeedAsync(db, CancellationToken.None).GetAwaiter().GetResult();

        public static async Task SeedAsync(DbContext db, CancellationToken cancellationToken)
        {
            // ---------- Step 1: everything an appointment points to ----------

            if (!await db.Set<Therapist>().AnyAsync(cancellationToken))
            {
                db.Set<Therapist>().AddRange(
                    new Therapist { FirstName = "John", LastName = "Therapist", Email = "john.therapist@example.com" },
                    new Therapist { FirstName = "Jane", LastName = "Therapist", Email = "jane.therapist@example.com" });
            }

            if (!await db.Set<Status>().AnyAsync(cancellationToken))
            {
                db.Set<Status>().AddRange(
                    new Status { Name = Scheduled },
                    new Status { Name = Completed },
                    new Status { Name = Cancelled });
            }

            if (!await db.Set<User>().AnyAsync(cancellationToken))
            {
                db.Set<User>().Add(new User { Email = "admin@example.com", RoleId = 1 });   // no Role table yet
            }

            if (!await db.Set<Customer>().AnyAsync(cancellationToken))
            {
                // Id 0 = let SQL Server assign it (identity column).
                db.Set<Customer>().AddRange(
                    new Customer(0, "Alice", "Martin", "alice.martin@example.com",
                        "101 Oak St", "Springfield", "IL", "62701",
                        phoneNumbers: [new PhoneNumber("312-555-0101", PhoneType.Mobile)],
                        contactPreference: ContactPreference.Email),

                    new Customer(0, "Brian", "Chen", "brian.chen@example.com",
                        "22 Elm Ave", "Springfield", "IL", "62702",
                        middleName: "L",
                        phoneNumbers:
                        [
                            new PhoneNumber("312-555-0102", PhoneType.Mobile),
                            new PhoneNumber("312-555-0103", PhoneType.Work)
                        ],
                        contactPreference: ContactPreference.Sms),

                    new Customer(0, "Carla", "Gomez", "carla.gomez@example.com",
                        "350 Maple Rd", "Springfield", "IL", "62703",
                        address2: "Apt 2B",
                        phoneNumbers: [new PhoneNumber("312-555-0104", PhoneType.Landline)],
                        contactPreference: ContactPreference.Phone),

                    new Customer(0, "David", "Okafor", "david.okafor@example.com",
                        "7 Pine Ct", "Springfield", "IL", "62704",
                        phoneNumbers: [new PhoneNumber("312-555-0105", PhoneType.Mobile)],
                        contactPreference: ContactPreference.Sms));
            }

            // Saving here gives every new row its database-generated Id,
            // which the appointments below need for CustomerId / TherapistId.
            await db.SaveChangesAsync(cancellationToken);

            // ---------- Step 2: appointments ----------

            if (await db.Set<Appointment>().AnyAsync(cancellationToken))
                return;

            var therapists = await db.Set<Therapist>().OrderBy(t => t.Id).Take(2).ToListAsync(cancellationToken);
            var customers = await db.Set<Customer>().OrderBy(c => c.Id).Take(4).ToListAsync(cancellationToken);
            var statuses = await db.Set<Status>().ToDictionaryAsync(s => s.Name, cancellationToken);
            var bookedBy = await db.Set<User>().OrderBy(u => u.Id).FirstOrDefaultAsync(cancellationToken);

            // Existing data that doesn't match what the sample needs: skip rather than fail startup.
            if (therapists.Count < 2 || customers.Count < 4 || bookedBy is null ||
                !statuses.ContainsKey(Scheduled) || !statuses.ContainsKey(Completed) || !statuses.ContainsKey(Cancelled))
                return;

            var (john, jane) = (therapists[0], therapists[1]);
            var (alice, brian, carla, david) = (customers[0], customers[1], customers[2], customers[3]);
            var today = DateTime.UtcNow.Date;

            // All times are 09:00–17:00 UTC, one hour long. Per therapist, no two overlap.
            Appointment Book(Therapist therapist, Customer customer, int daysFromToday, int startHour, string status) => new()
            {
                Therapist = therapist,
                Customer = customer,
                StartDateTime = today.AddDays(daysFromToday).AddHours(startHour),
                EndDateTime = today.AddDays(daysFromToday).AddHours(startHour + 1),
                Status = statuses[status],
                BookedBy = bookedBy
            };

            db.Set<Appointment>().AddRange(
                // John
                Book(john, alice, 14, 9, Scheduled),
                Book(john, brian, 7, 10, Scheduled),
                Book(john, carla, 1, 13, Scheduled),
                Book(john, david, -3, 11, Completed),   // in the past

                // Jane
                Book(jane, brian, 14, 9, Scheduled),
                Book(jane, alice, 7, 14, Scheduled),
                Book(jane, david, 1, 15, Scheduled),
                Book(jane, carla, 3, 10, Cancelled));

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
