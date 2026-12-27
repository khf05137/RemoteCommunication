using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace ProtocolTestApp
{
    partial class __formdesigner_disabler__ { };

    partial class Form1
    {
        IFileTransfer ftpSession;
        TextBox ftpLocalPath;
        TextBox ftpRemotePath;

        void InitializeTestControls_FTP()
        {
            ResizeProtocolTab(tabPageFTP, groupBoxFTPSettings, groupBoxFTPLog, textBoxFTPLog, 250);

            ftpLocalPath = AddTextBox(tabPageFTP, "Local file:", 12, 174, 540);
            ftpRemotePath = AddTextBox(tabPageFTP, "Remote file:", 12, 210, 540);
            AddButton(tabPageFTP, "Browse...", 645, 172, 90, buttonFTPBrowse_Click);
            AddButton(tabPageFTP, "Upload", 745, 208, 90, buttonFTPUpload_Click);
            AddButton(tabPageFTP, "Download", 845, 208, 100, buttonFTPDownload_Click);

            buttonFTPDisconnect.Enabled = false;
        }

        async void buttonFTPConnect_Click(object sender, EventArgs e)
        {
            if (ftpSession != null) return;
            buttonFTPConnect.Enabled = false;
            try
            {
                int port = ReadPort(textBoxFTPPort, "FTP");
                string host = Required(textBoxFTPHost.Text, "Host");
                string user = Required(textBoxFTPUsername.Text, "Username");
                LogMessage("FTP", "Connecting to " + host + ":" + port + " as " + user);
                ftpSession = await RemoteFileTransfer.OpenAsync(new TransferSettings
                {
                    Protocol = "FTP",
                    Host = host,
                    Port = port,
                    User = user,
                    KeepAlive = checkBoxFTPKeepAlive.Checked
                }, textBoxFTPPassword.Text, lifetime.Token);
                buttonFTPDisconnect.Enabled = true;
                LogMessage("FTP", "Connected.");
            }
            catch (Exception ex)
            {
                LogMessage("FTP", "Connection failed: " + ex.Message);
            }
            finally
            {
                buttonFTPConnect.Enabled = ftpSession == null && !closing;
            }
        }

        void buttonFTPDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectTransfer("FTP", ref ftpSession, buttonFTPConnect, buttonFTPDisconnect);
        }

        void buttonFTPBrowse_Click(object sender, EventArgs e)
        {
            BrowseLocalFile(ftpLocalPath);
        }

        async void buttonFTPUpload_Click(object sender, EventArgs e)
        {
            await TransferAsync("FTP", ftpSession, ftpLocalPath.Text, ftpRemotePath.Text, true);
        }

        async void buttonFTPDownload_Click(object sender, EventArgs e)
        {
            await DownloadAsync("FTP", ftpSession, ftpLocalPath, ftpRemotePath.Text);
        }

        void Form1_FormClosing_FTP()
        {
            DisposeSession(ftpSession);
        }
    }
}
