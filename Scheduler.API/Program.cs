using Microsoft.EntityFrameworkCore;
using Scheduler.API.BackgroundServices;
using Scheduler.API.Hubs;
using Scheduler.Core.Interfaces;
using Scheduler.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<SchedulerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Scheduler") ?? throw new InvalidOperationException("Connection string 'SchedulerDbContext' not found."))
    .UseSeeding((db, _) => SchedulerSeeder.Seed(db))
    .UseAsyncSeeding((db, _, cancellationToken) => SchedulerSeeder.SeedAsync(db, cancellationToken)));

builder.Services.AddSignalR(); // Configure the HTTP request pipeline.

builder.Services.AddHostedService<TestMessageService>();
builder.Services.AddHostedService<AppointmentSimulatorService>();

builder.Services.AddSingleton<IAppointmentNotifier, SignalRAppointmentNotifier>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SchedulerDbContext>();
    await db.Database.MigrateAsync();   // creates the DB if missing, applies migrations, then runs UseAsyncSeeding
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<AppointmentsHub>("/hubs/appointments");

app.Run();
