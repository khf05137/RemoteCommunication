using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace CommonNetTestApp
{
    /// <summary>
    /// SCP でリモートホストとファイルを送受信するテストページです。
    /// </summary>
    public partial class ScpPage : UserControl
    {
        public ScpPage()
        {
            InitializeComponent();
        }

        private void btnBrowseLocal_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtLocal.Text = dialog.FileName;
                }
            }
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {
            await TransferAsync(false);
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            await TransferAsync(true);
        }

        private async Task TransferAsync(bool download)
        {
            string local = txtLocal.Text.Trim();
            string remote = txtRemote.Text.Trim();
            if (local.Length == 0 || remote.Length == 0)
            {
                Log("[警告] ローカルファイルとリモートパスの両方を入力してください。");
                return;
            }
            if (!download && !File.Exists(local))
            {
                Log("[エラー] ローカルファイルが存在しません: " + local);
                return;
            }

            SetBusy(true);
            try
            {
                var settings = new TransferSettings
                {
                    Protocol = "SCP",
                    Host = txtHost.Text.Trim(),
                    User = txtUser.Text.Trim(),
                    ScpPort = ParsePort(txtPort.Text, 22),
                    HostKeySha256 = txtHostKey.Text.Trim(),
                    TimeoutMs = (int)numTimeout.Value,
                };
                Log(string.Format("[{0}] 接続中... {1}:{2}",
                    DateTime.Now.ToString("HH:mm:ss"), settings.Host, settings.ScpPort));
                using (var files = await RemoteFileTransfer.OpenAsync(settings, txtPassword.Text))
                {
                    if (download)
                    {
                        await files.DownloadAsync(remote, local);
                        Log("ダウンロード完了: " + remote + " -> " + local);
                    }
                    else
                    {
                        await files.UploadAsync(local, remote);
                        Log("アップロード完了: " + local + " -> " + remote);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[エラー] " + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void Log(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
        }

        private void SetBusy(bool busy)
        {
            btnUpload.Enabled = !busy;
            btnDownload.Enabled = !busy;
            btnBrowseLocal.Enabled = !busy;
        }

        private static int ParsePort(string text, int fallback)
        {
            int port;
            return int.TryParse(text, out port) ? port : fallback;
        }
    }
}