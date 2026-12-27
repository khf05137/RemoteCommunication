using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace ProtocolTestApp
{
    partial class __formdesigner_disabler__ { };

    partial class Form1
    {
        IFileTransfer scpSession;
        TextBox scpHostKey;
        TextBox scpLocalPath;
        TextBox scpRemotePath;

        void InitializeTestControls_SCP()
        {
            ResizeProtocolTab(tabPageSCP, groupBoxSCPSettings, groupBoxSCPLog, textBoxSCPLog, 250);

            labelSCPKeyFile.Visible = false;
            textBoxSCPKeyFile.Visible = false;
            comboBoxSCPAuthMethod.Visible = false;

            scpHostKey = AddSettingsTextBox(groupBoxSCPSettings, "Host Key SHA256:", 275, 14, 650);

            scpLocalPath = AddTextBox(tabPageSCP, "Local file:", 12, 174, 540);
            scpRemotePath = AddTextBox(tabPageSCP, "Remote file:", 12, 210, 540);
            AddButton(tabPageSCP, "Browse...", 645, 172, 90, buttonSCPBrowse_Click);
            AddButton(tabPageSCP, "Upload", 745, 208, 90, buttonSCPUpload_Click);
            AddButton(tabPageSCP, "Download", 845, 208, 100, buttonSCPDownload_Click);

            buttonSCPDisconnect.Enabled = false;
        }

        async void buttonSCPConnect_Click(object sender, EventArgs e)
        {
            if (scpSession != null) return;
            buttonSCPConnect.Enabled = false;
            try
            {
                int port = ReadPort(textBoxSCPPort, "SCP");
                string host = Required(textBoxSCPHost.Text, "Host");
                string user = Required(textBoxSCPUsername.Text, "Username");
                string hostKey = Required(scpHostKey.Text, "Host Key SHA256");
                LogMessage("SCP", "Connecting to " + host + ":" + port + " as " + user);
                scpSession = await RemoteFileTransfer.OpenAsync(new TransferSettings
                {
                    Protocol = "SCP",
                    Host = host,
                    Port = port,
                    User = user,
                    HostKeySha256 = hostKey
                }, textBoxSCPPassword.Text, lifetime.Token);
                buttonSCPDisconnect.Enabled = true;
                LogMessage("SCP", "Connected; the host key fingerprint matched.");
            }
            catch (Exception ex)
            {
                LogMessage("SCP", "Connection failed: " + ex.Message);
            }
            finally
            {
                buttonSCPConnect.Enabled = scpSession == null && !closing;
            }
        }

        void buttonSCPDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectTransfer("SCP", ref scpSession, buttonSCPConnect, buttonSCPDisconnect);
        }

        void buttonSCPBrowse_Click(object sender, EventArgs e)
        {
            BrowseLocalFile(scpLocalPath);
        }

        async void buttonSCPUpload_Click(object sender, EventArgs e)
        {
            await TransferAsync("SCP", scpSession, scpLocalPath.Text, scpRemotePath.Text, true);
        }

        async void buttonSCPDownload_Click(object sender, EventArgs e)
        {
            await DownloadAsync("SCP", scpSession, scpLocalPath, scpRemotePath.Text);
        }

        void Form1_FormClosing_SCP()
        {
            DisposeSession(scpSession);
        }
    }
}
