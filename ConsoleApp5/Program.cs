using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5;
class Program
{
    static async Task Main()
    {
        int port = 5000;
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine($"Server started on port {port}");

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            _ = Task.Run(() => HandleClient(client));
        }
    }

    static async Task HandleClient(TcpClient client)
    {
        try
        {
            using (client)
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true))
            using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                string? path = await reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(path))
                {
                    await writer.WriteAsync("ERROR: Empty path");
                    return;
                }

                if (!File.Exists(path))
                {
                    await writer.WriteAsync("ERROR: File not found");
                    return;
                }

                // Якщо файл великий краще віддавати частинами, але для простого завдання читаємо весь
                string content = await File.ReadAllTextAsync(path, Encoding.UTF8);
                await writer.WriteAsync(content);
            }
        }
        catch (Exception ex)
        {
            try
            {
                // Якщо ще є можливість щось відповісти
                if (client.Connected)
                {
                    using var stream = client.GetStream();
                    using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                    await writer.WriteAsync("ERROR: " + ex.Message);
                }
            }
            catch {}
        }
    }
}
