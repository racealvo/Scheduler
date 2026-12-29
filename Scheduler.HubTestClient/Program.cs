using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("Press any key once the API is running...");
Console.ReadKey();

// 1. build the connection with HubConnectionBuilder
var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7283/hubs/appointments")
    .Build();

connection.On<string>("ReceiveMessage", (message) =>
{
    Console.WriteLine($"Received message from hub: {message}");
});

// 2. StartAsync()
await connection.StartAsync();

// 3. InvokeAsync<string>("Ping") and print the result
var pingResult = await connection.InvokeAsync<string>("Ping");
Console.WriteLine($"Ping result: {pingResult}");

var echoMessage = "Hello, Hub!";
var echoResult = await connection.InvokeAsync<string>("Echo", echoMessage);
Console.WriteLine($"Echo result: {echoResult}");

Console.WriteLine("All Done! Press any key to terminate.");
Console.ReadKey();

// 4. StopAsync()
await connection.StopAsync();

