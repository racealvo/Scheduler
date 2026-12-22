using Scheduler.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Scheduler.Core.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<SchedulerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Scheduler") ?? throw new InvalidOperationException("Connection string 'SchedulerDbContext' not found."))
    .UseAsyncSeeding(async (db, _, cancellationToken) =>
    {
        var changed = false;

        if (!await db.Set<Therapist>().AnyAsync())
        {
            db.Set<Therapist>().AddRange(
                new Therapist
                {
                    FirstName = "John",
                    LastName = "Therapist",
                    Email = "john.therapist@example.com"
                },
                new Therapist
                {
                    FirstName = "Jane",
                    LastName = "Therapist",
                    Email = "jane.therapist@example.com"
                }
            );
            changed = true;
        }

        if (changed)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SchedulerDbContext>();
    await db.Database.MigrateAsync();   // creates the DB if missing, applies migrations, then runs UseAsyncSeeding
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
