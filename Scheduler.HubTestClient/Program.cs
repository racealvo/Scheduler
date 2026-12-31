using Microsoft.AspNetCore.SignalR.Client;
using Scheduler.Contracts;
using Scheduler.Contracts.Messages;

Console.WriteLine("Press any key once the API is running...");
Console.ReadKey();

// 1. build the connection with HubConnectionBuilder
var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7283/hubs/appointments")
    .WithAutomaticReconnect()
    .Build();

connection.On<string>(nameof(IAppointmentClient.ReceiveMessage), (message) =>
{
    Console.WriteLine($"Received message from hub: {message}");
});

connection.On<AppointmentStatusChange>(nameof(IAppointmentClient.AppointmentUpdated), (change) =>
{
    Console.WriteLine($"Appointment {change.AppointmentId} (therapist {change.TherapistId}): {change.Status} at {change.StartUtc:g}");
});

// Reconnection test code
connection.Reconnecting += error =>
{
    Console.WriteLine($"Connection lost. Reconnecting... ({error?.Message})");
    return Task.CompletedTask;
};

connection.Reconnected += connectionId =>
{
    Console.WriteLine($"Reconnected. New ConnectionId: {connectionId}");
    return Task.CompletedTask;
};

connection.Closed += error =>
{
    Console.WriteLine($"Connection closed. ({error?.Message})");
    return Task.CompletedTask;
};

// 2. StartAsync()
await connection.StartAsync();

Console.WriteLine("Connection started. Enter therapist id (1 or 2): ");
var therapistId = int.Parse(Console.ReadLine() ?? "1"); // Wait for user input before subscribing to a therapist - default 1
await connection.InvokeAsync(nameof(IAppointmentsHub.SubscribeToTherapist), therapistId);

// 3. InvokeAsync<string>("Ping") and print the result
var pingResult = await connection.InvokeAsync<string>(nameof(IAppointmentsHub.Ping));
Console.WriteLine($"Ping result: {pingResult}");

var echoMessage = "Hello, Hub!";
var echoResult = await connection.InvokeAsync<string>(nameof(IAppointmentsHub.Echo), echoMessage);
Console.WriteLine($"Echo result: {echoResult}");

Console.WriteLine("All Done! Press any key to terminate.");
Console.ReadKey();

// 4. StopAsync()
await connection.StopAsync();

