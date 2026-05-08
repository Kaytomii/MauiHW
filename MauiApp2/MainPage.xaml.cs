using Microsoft.Maui.Dispatching;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            MyTcpServer.OnLog += (msg) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LogEditor.Text += msg + "\n";
                });
            };

            MyTcpServer.OnPortInfo += (port) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    PortLabel.Text = $"Port: {port}";
                });
            };
        }

        private void OnStartClicked(object sender, EventArgs e)
        {
            Task.Run(() => MyTcpServer.RunAsync());
            StartBtn.IsEnabled = false;
        }
    }
}
