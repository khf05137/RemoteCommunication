using System;
using System.Windows.Forms;
using Common.Net.Providers;

namespace CommonNetTestApp
{
    /// <summary>
    /// Telnet 経由でリモートのコマンドを実行して出力を確認するテストページです。
    /// </summary>
    public partial class TelnetPage : UserControl
    {
        public TelnetPage()
        {
            InitializeComponent();
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            string command = txtCommand.Text.Trim();
            if (command.Length == 0)
            {
                AppendOutput("[警告] コマンドを入力してください。");
                return;
            }

            SetBusy(true);
            try
            {
                var settings = new RemoteSettings
                {
                    Protocol = "Telnet",
                    Host = txtHost.Text.Trim(),
                    User = txtUser.Text.Trim(),
                    TelnetPort = ParsePort(txtPort.Text, 23),
                    LoginPrompt = txtLoginPrompt.Text,
                };
                AppendOutput(string.Format("[{0}] 接続中... {1}:{2}",
                    DateTime.Now.ToString("HH:mm:ss"), settings.Host, settings.TelnetPort));
                using (var shell = await RemoteShell.OpenAsync(settings, txtPassword.Text))
                {
                    AppendOutput("$ " + command);
                    CommandResult result = await shell.ExecuteAsync(command, (int)numTimeout.Value);
                    foreach (string line in result.Output)
                    {
                        AppendOutput(line);
                    }
                }
            }
            catch (Exception ex)
            {
                AppendOutput("[エラー] " + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void AppendOutput(string line)
        {
            txtOutput.AppendText(line + Environment.NewLine);
        }

        private void SetBusy(bool busy)
        {
            btnExecute.Enabled = !busy;
        }

        private static int ParsePort(string text, int fallback)
        {
            int port;
            return int.TryParse(text, out port) ? port : fallback;
        }
    }
}