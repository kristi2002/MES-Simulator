using System.Net.Sockets;
using System.Text;
using System.Text.Json;

// Machine Simulator - sends telemetry over TCP to the MES API
var host = args.Length > 0 ? args[0] : "localhost";
var port = args.Length > 1 ? int.Parse(args[1]) : 5555;
var machineId = args.Length > 2 ? args[2] : "M1";

Console.WriteLine($"Machine Simulator - Connecting to {host}:{port} as {machineId}");
Console.WriteLine("Press Ctrl+C to stop.\n");

var random = new Random();

while (true)
{
    try
    {
        using var client = new TcpClient();
        await client.ConnectAsync(host, port);
        using var stream = client.GetStream();

        Console.WriteLine($"Connected. Sending telemetry...");

        while (client.Connected)
        {
            var reading = new
            {
                MachineId = machineId,
                Timestamp = DateTime.UtcNow.ToString("O"),
                Temperature = 20 + random.NextDouble() * 60,
                Pressure = 1 + random.NextDouble() * 4,
                Vibration = random.NextDouble() * 0.5,
                Speed = 100 + random.NextDouble() * 900,
                Status = random.Next(100) < 5 ? "WARNING" : (random.Next(100) < 2 ? "ERROR" : "RUNNING")
            };

            var json = JsonSerializer.Serialize(reading) + "\n";
            var bytes = Encoding.UTF8.GetBytes(json);
            await stream.WriteAsync(bytes);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Sent: {reading.Status} T={reading.Temperature:F0} P={reading.Pressure:F1}");

            await Task.Delay(TimeSpan.FromSeconds(1));
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Connection lost: {ex.Message}. Reconnecting in 3s...");
        await Task.Delay(3000);
    }
}
