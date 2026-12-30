using System;
using System.IO;
using System.Threading;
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
        private CancellationTokenSource cts;

        public ScpPage()
        {
            InitializeComponent();
            Disposed += ScpPageDisposed;
        }

        private void ScpPageDisposed(object sender, EventArgs e)
        {
            if (cts != null) cts.Cancel();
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
            if (download && File.Exists(local) && !ConfirmOverwrite(local))
            {
                Log("[中止] ダウンロードを中止しました。");
                return;
            }

            SetBusy(true);
            cts = new CancellationTokenSource();
            try
            {
                var settings = new TransferSettings
                {
                    Protocol = "SCP",
                    Host = txtHost.Text.Trim(),
                    User = txtUser.Text.Trim(),
                    ScpPort = (int)numPort.Value,
                    HostKeySha256 = txtHostKey.Text.Trim(),
                    TimeoutMs = (int)numTimeout.Value,
                };
                Log(string.Format("[{0}] 接続中... {1}:{2}",
                    DateTime.Now.ToString("HH:mm:ss"), settings.Host, settings.ScpPort));
                using (var files = await RemoteFileTransfer.OpenAsync(settings, txtPassword.Text, cts.Token))
                {
                    if (download)
                    {
                        await files.DownloadAsync(remote, local, cts.Token);
                        Log("ダウンロード完了: " + remote + " -> " + local);
                    }
                    else
                    {
                        await files.UploadAsync(local, remote, cts.Token);
                        Log("アップロード完了: " + local + " -> " + remote);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Log("[キャンセル] 処理をキャンセルしました。");
            }
            catch (Exception ex)
            {
                Log("[エラー] " + ex.Message);
            }
            finally
            {
                SetBusy(false);
                cts.Dispose();
                cts = null;
            }
        }

        private bool ConfirmOverwrite(string local)
        {
            DialogResult answer = MessageBox.Show(this,
                "ローカルファイルが既に存在します。上書きしますか？" + Environment.NewLine + local,
                "上書き確認", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            return answer == DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cts != null) cts.Cancel();
        }

        private void Log(string message)
        {
            if (IsDisposed) return;
            txtLog.AppendText(message + Environment.NewLine);
        }

        private void SetBusy(bool busy)
        {
            btnUpload.Enabled = !busy;
            btnDownload.Enabled = !busy;
            btnBrowseLocal.Enabled = !busy;
            btnCancel.Enabled = busy;
        }
    }
}