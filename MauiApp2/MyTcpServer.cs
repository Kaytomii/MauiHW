using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MauiApp2
{
    internal class MyTcpServer
    {
        private static readonly int _PORT = 5000;
        public static event Action<string>? OnLog;
        public static event Action<int>? OnPortInfo;

        private static async Task HandleClientAsync(TcpClient client)
        {
            using NetworkStream stream = client.GetStream();
            using StreamReader sr = new StreamReader(stream, Encoding.UTF8);

            try
            {
                while (true)
                {
                    string? messageFromClient = await sr.ReadLineAsync();
                    if (messageFromClient == null)
                        break;

                    OnLog?.Invoke($"Server received: {messageFromClient}");

                    string response = "OK\n";
                    byte[] bytesResponse = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(bytesResponse, 0, bytesResponse.Length);
                }
            }
            catch (Exception ex)
            {
                OnLog?.Invoke(ex.Message);
            }
            finally
            {
                OnLog?.Invoke($"Client disconnected {client.Client.RemoteEndPoint}");
                client.Close();
            }
        }

        public static async Task RunAsync()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, _PORT);
            listener.Start();

            OnPortInfo?.Invoke(_PORT);
            OnLog?.Invoke("Server has been started");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                OnLog?.Invoke($"Client connected {client.Client.RemoteEndPoint}");
                _ = HandleClientAsync(client);
            }
        }
    }
}
