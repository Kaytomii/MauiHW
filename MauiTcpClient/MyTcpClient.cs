using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace MauiTcpClient
{
    internal class MyTcpClient
    {
        private TcpClient? _client;
        private NetworkStream? _stream;

        public event Action<string>? OnLog;

        public async Task<bool> ConnectAsync(string host, int port)
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                _stream = _client.GetStream();
                OnLog?.Invoke("Connected to server");
                _ = ListenAsync();
                return true;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke(ex.Message);
                return false;
            }
        }

        private async Task ListenAsync()
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                int bytes = await _stream!.ReadAsync(buffer, 0, buffer.Length);
                if (bytes == 0)
                    break;

                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                OnLog?.Invoke($"Server: {msg}");
            }
        }

        public async Task SendAsync(string message)
        {
            if (_stream == null)
                return;

            message += "\n";
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _stream.WriteAsync(data, 0, data.Length);
        }
    }
}
