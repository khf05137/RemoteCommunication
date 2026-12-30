using System;
using System.Threading;
using System.Windows.Forms;
using Common.Net.Providers;

namespace CommonNetTestApp
{
    /// <summary>
    /// Telnet 経由でリモートのコマンドを実行して出力を確認するテストページです。
    /// </summary>
    public partial class TelnetPage : UserControl
    {
        private CancellationTokenSource cts;

        public TelnetPage()
        {
            InitializeComponent();
            Disposed += TelnetPageDisposed;
        }

        private void TelnetPageDisposed(object sender, EventArgs e)
        {
            if (cts != null) cts.Cancel();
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
            cts = new CancellationTokenSource();
            try
            {
                var settings = new RemoteSettings
                {
                    Protocol = "Telnet",
                    Host = txtHost.Text.Trim(),
                    User = txtUser.Text.Trim(),
                    TelnetPort = (int)numPort.Value,
                    LoginPrompt = txtLoginPrompt.Text,
                };
                AppendOutput(string.Format("[{0}] 接続中... {1}:{2}",
                    DateTime.Now.ToString("HH:mm:ss"), settings.Host, settings.TelnetPort));
                using (var shell = await RemoteShell.OpenAsync(settings, txtPassword.Text, cts.Token))
                {
                    AppendOutput("$ " + command);
                    CommandResult result = await shell.ExecuteAsync(command, (int)numTimeout.Value, cts.Token);
                    foreach (string line in result.Output)
                    {
                        AppendOutput(line);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                AppendOutput("[キャンセル] 処理をキャンセルしました。");
            }
            catch (Exception ex)
            {
                AppendOutput("[エラー] " + ex.Message);
            }
            finally
            {
                SetBusy(false);
                cts.Dispose();
                cts = null;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cts != null) cts.Cancel();
        }

        private void AppendOutput(string line)
        {
            if (IsDisposed) return;
            txtOutput.AppendText(line + Environment.NewLine);
        }

        private void SetBusy(bool busy)
        {
            btnExecute.Enabled = !busy;
            btnCancel.Enabled = busy;
        }
    }
}