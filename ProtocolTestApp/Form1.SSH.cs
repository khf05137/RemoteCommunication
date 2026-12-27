using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace ProtocolTestApp
{
    partial class __formdesigner_disabler__ { };

    partial class Form1
    {
        IRemoteShell sshSession;
        TextBox sshHostKey;
        TextBox sshCommand;

        private void InitializeTestControls_SSH()
        {
            ResizeProtocolTab(tabPageSSH, groupBoxSSHSettings, groupBoxSSHLog, textBoxSSHLog, 214);

            labelSSHKeyFile.Visible = false;
            textBoxSSHKeyFile.Visible = false;
            comboBoxSSHAuthMethod.Visible = false;

            sshHostKey = AddSettingsTextBox(groupBoxSSHSettings, "Host Key SHA256:", 275, 14, 650);

            sshCommand = AddTextBox(tabPageSSH, "Command:", 12, 174, 730);
            AddButton(tabPageSSH, "Run", 845, 172, 90, buttonSSHRun_Click);

            buttonSSHDisconnect.Enabled = false;
        }

        async void buttonSSHConnect_Click(object sender, EventArgs e)
        {
            if (sshSession != null) return;
            buttonSSHConnect.Enabled = false;
            try
            {
                int port = ReadPort(textBoxSSHPort, "SSH");
                string host = Required(textBoxSSHHost.Text, "Host");
                string user = Required(textBoxSSHUsername.Text, "Username");
                string hostKey = Required(sshHostKey.Text, "Host Key SHA256");
                LogMessage("SSH", "Connecting to " + host + ":" + port + " as " + user);
                sshSession = await RemoteShell.OpenAsync(new RemoteSettings
                {
                    Protocol = "SSH",
                    Host = host,
                    Port = port,
                    User = user,
                    HostKeySha256 = hostKey
                }, textBoxSSHPassword.Text, lifetime.Token);
                buttonSSHDisconnect.Enabled = true;
                LogMessage("SSH", "Connected; the host key fingerprint matched.");
            }
            catch (Exception ex)
            {
                LogMessage("SSH", "Connection failed: " + ex.Message);
            }
            finally
            {
                buttonSSHConnect.Enabled = sshSession == null && !closing;
            }
        }

        async void buttonSSHRun_Click(object sender, EventArgs e)
        {
            await RunCommandAsync("SSH", sshSession, sshCommand.Text);
        }

        void buttonSSHDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectShell("SSH", ref sshSession, buttonSSHConnect, buttonSSHDisconnect);
        }

        void Form1_FormClosing_SSH()
        {
            DisposeSession(sshSession);
        }
    }
}
