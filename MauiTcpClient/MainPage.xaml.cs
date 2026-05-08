using MauiTcpClient;

namespace MauiTcpClient
{
    public partial class MainPage : ContentPage
    {
        private readonly MyTcpClient _client = new MyTcpClient();

        public MainPage()
        {
            InitializeComponent();

            _client.OnLog += (msg) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LogEditor.Text += msg + "\n";
                });
            };
        }

        private async void OnConnectClicked(object sender, EventArgs e)
        {
            string host = HostEntry.Text?.Trim() ?? "";
            int port = int.Parse(PortEntry.Text);

            await _client.ConnectAsync(host, port);
        }

        private async void OnSendClicked(object sender, EventArgs e)
        {
            string msg = MessageEntry.Text;
            await _client.SendAsync(msg);
        }
    }
}
