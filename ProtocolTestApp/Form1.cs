using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace ProtocolTestApp
{
    public partial class Form1 : Form
    {
        readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        IRemoteShell sshSession;
        IRemoteShell telnetSession;
        IFileTransfer scpSession;
        IFileTransfer ftpSession;
        TextBox sshHostKey;
        TextBox scpHostKey;
        TextBox sshCommand;
        TextBox telnetCommand;
        TextBox scpLocalPath;
        TextBox scpRemotePath;
        TextBox ftpLocalPath;
        TextBox ftpRemotePath;
        bool closing;

        public Form1()
        {
            InitializeComponent();
            InitializeTestControls();
        }

        void InitializeTestControls()
        {
            Text = "Protocol Test App";
            ClientSize = new Size(1000, 700);
            tabControl1.Size = new Size(976, 676);
            ResizeProtocolTab(tabPageSSH, groupBoxSSHSettings, groupBoxSSHLog, textBoxSSHLog, 214);
            ResizeProtocolTab(tabPageTelnet, groupBoxTelnetSettings, groupBoxTelnetLog, textBoxTelnetLog, 214);
            ResizeProtocolTab(tabPageSCP, groupBoxSCPSettings, groupBoxSCPLog, textBoxSCPLog, 250);
            ResizeProtocolTab(tabPageFTP, groupBoxFTPSettings, groupBoxFTPLog, textBoxFTPLog, 250);

            labelSSHKeyFile.Visible = false;
            textBoxSSHKeyFile.Visible = false;
            comboBoxSSHAuthMethod.Visible = false;
            labelSCPKeyFile.Visible = false;
            textBoxSCPKeyFile.Visible = false;
            comboBoxSCPAuthMethod.Visible = false;
            labelTelnetLoginPrompt.Text = "Shell Prompt:";
            foreach (TextBox log in new[] { textBoxSSHLog, textBoxTelnetLog, textBoxSCPLog, textBoxFTPLog })
                log.ReadOnly = true;

            sshHostKey = AddSettingsTextBox(groupBoxSSHSettings, "Host Key SHA256:", 275, 14, 650);
            scpHostKey = AddSettingsTextBox(groupBoxSCPSettings, "Host Key SHA256:", 275, 14, 650);
            sshCommand = AddTextBox(tabPageSSH, "Command:", 12, 174, 730);
            telnetCommand = AddTextBox(tabPageTelnet, "Command:", 12, 174, 730);
            AddButton(tabPageSSH, "Run", 845, 172, 90, buttonSSHRun_Click);
            AddButton(tabPageTelnet, "Run", 845, 172, 90, buttonTelnetRun_Click);

            scpLocalPath = AddTextBox(tabPageSCP, "Local file:", 12, 174, 540);
            scpRemotePath = AddTextBox(tabPageSCP, "Remote file:", 12, 210, 540);
            ftpLocalPath = AddTextBox(tabPageFTP, "Local file:", 12, 174, 540);
            ftpRemotePath = AddTextBox(tabPageFTP, "Remote file:", 12, 210, 540);
            AddButton(tabPageSCP, "Browse...", 645, 172, 90, buttonSCPBrowse_Click);
            AddButton(tabPageSCP, "Upload", 745, 208, 90, buttonSCPUpload_Click);
            AddButton(tabPageSCP, "Download", 845, 208, 100, buttonSCPDownload_Click);
            AddButton(tabPageFTP, "Browse...", 645, 172, 90, buttonFTPBrowse_Click);
            AddButton(tabPageFTP, "Upload", 745, 208, 90, buttonFTPUpload_Click);
            AddButton(tabPageFTP, "Download", 845, 208, 100, buttonFTPDownload_Click);

            buttonSSHDisconnect.Enabled = false;
            buttonTelnetDisconnect.Enabled = false;
            buttonSCPDisconnect.Enabled = false;
            buttonFTPDisconnect.Enabled = false;
            FormClosing += Form1_FormClosing;
        }

        static void ResizeProtocolTab(TabPage page, GroupBox settings, GroupBox log, TextBox logText, int logTop)
        {
            page.Size = new Size(968, 648);
            settings.Size = new Size(956, 160);
            log.Location = new Point(6, logTop);
            log.Size = new Size(956, 382);
            logText.Size = new Size(944, 354);
        }

        static TextBox AddSettingsTextBox(GroupBox parent, string labelText, int x, int y, int width)
        {
            var label = new Label { AutoSize = true, Location = new Point(x, y + 3), Text = labelText };
            var textBox = new TextBox { Location = new Point(x + 120, y), Size = new Size(width - 120, 23), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            parent.Controls.Add(label);
            parent.Controls.Add(textBox);
            return textBox;
        }

        static TextBox AddTextBox(Control parent, string labelText, int x, int y, int width)
        {
            var label = new Label { AutoSize = true, Location = new Point(x, y + 4), Text = labelText };
            var textBox = new TextBox { Location = new Point(x + 78, y), Size = new Size(width, 23), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            parent.Controls.Add(label);
            parent.Controls.Add(textBox);
            return textBox;
        }

        static void AddButton(Control parent, string text, int x, int y, int width, EventHandler click)
        {
            var button = new Button { Location = new Point(x, y), Size = new Size(width, 27), Text = text, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            button.Click += click;
            parent.Controls.Add(button);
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

        async void buttonTelnetConnect_Click(object sender, EventArgs e)
        {
            if (telnetSession != null) return;
            buttonTelnetConnect.Enabled = false;
            try
            {
                int port = ReadPort(textBoxTelnetPort, "Telnet");
                string host = Required(textBoxTelnetHost.Text, "Host");
                string user = Required(textBoxTelnetUsername.Text, "Username");
                string prompt = Required(textBoxTelnetLoginPrompt.Text, "Shell Prompt");
                LogMessage("Telnet", "Connecting to " + host + ":" + port + " as " + user);
                telnetSession = await RemoteShell.OpenAsync(new RemoteSettings
                {
                    Protocol = "Telnet",
                    Host = host,
                    Port = port,
                    User = user,
                    LoginPrompt = prompt
                }, textBoxTelnetPassword.Text, lifetime.Token);
                buttonTelnetDisconnect.Enabled = true;
                LogMessage("Telnet", "Connected.");
            }
            catch (Exception ex)
            {
                LogMessage("Telnet", "Connection failed: " + ex.Message);
            }
            finally
            {
                buttonTelnetConnect.Enabled = telnetSession == null && !closing;
            }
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

        async void buttonSSHRun_Click(object sender, EventArgs e)
        {
            await RunCommandAsync("SSH", sshSession, sshCommand.Text);
        }

        async void buttonTelnetRun_Click(object sender, EventArgs e)
        {
            await RunCommandAsync("Telnet", telnetSession, telnetCommand.Text);
        }

        async Task RunCommandAsync(string protocol, IRemoteShell session, string command)
        {
            if (session == null)
            {
                LogMessage(protocol, "Connect before running a command.");
                return;
            }
            if (string.IsNullOrWhiteSpace(command))
            {
                LogMessage(protocol, "Enter a command to run.");
                return;
            }
            try
            {
                LogMessage(protocol, "> " + command);
                CommandResult result = await session.ExecuteAsync(command, 10000, lifetime.Token);
                if (result.Output.Length == 0) LogMessage(protocol, "(No output.)");
                foreach (string line in result.Output) LogMessage(protocol, line);
            }
            catch (Exception ex)
            {
                LogMessage(protocol, "Command failed: " + ex.Message);
            }
        }

        void buttonSSHDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectShell("SSH", ref sshSession, buttonSSHConnect, buttonSSHDisconnect);
        }

        void buttonTelnetDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectShell("Telnet", ref telnetSession, buttonTelnetConnect, buttonTelnetDisconnect);
        }

        void buttonSCPDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectTransfer("SCP", ref scpSession, buttonSCPConnect, buttonSCPDisconnect);
        }

        void buttonFTPDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectTransfer("FTP", ref ftpSession, buttonFTPConnect, buttonFTPDisconnect);
        }

        void DisconnectShell(string protocol, ref IRemoteShell session, Button connect, Button disconnect)
        {
            if (session == null) return;
            try
            {
                session.Dispose();
                LogMessage(protocol, "Disconnected.");
            }
            catch (Exception ex)
            {
                LogMessage(protocol, "Disconnect failed: " + ex.Message);
            }
            finally
            {
                session = null;
                connect.Enabled = !closing;
                disconnect.Enabled = false;
            }
        }

        void DisconnectTransfer(string protocol, ref IFileTransfer session, Button connect, Button disconnect)
        {
            if (session == null) return;
            try
            {
                session.Dispose();
                LogMessage(protocol, "Disconnected.");
            }
            catch (Exception ex)
            {
                LogMessage(protocol, "Disconnect failed: " + ex.Message);
            }
            finally
            {
                session = null;
                connect.Enabled = !closing;
                disconnect.Enabled = false;
            }
        }

        void buttonSCPBrowse_Click(object sender, EventArgs e)
        {
            BrowseLocalFile(scpLocalPath);
        }

        void buttonFTPBrowse_Click(object sender, EventArgs e)
        {
            BrowseLocalFile(ftpLocalPath);
        }

        void BrowseLocalFile(TextBox path)
        {
            using (var dialog = new OpenFileDialog { CheckFileExists = true, FileName = path.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) path.Text = dialog.FileName;
            }
        }

        async void buttonSCPUpload_Click(object sender, EventArgs e)
        {
            await TransferAsync("SCP", scpSession, scpLocalPath.Text, scpRemotePath.Text, true);
        }

        async void buttonFTPUpload_Click(object sender, EventArgs e)
        {
            await TransferAsync("FTP", ftpSession, ftpLocalPath.Text, ftpRemotePath.Text, true);
        }

        async void buttonSCPDownload_Click(object sender, EventArgs e)
        {
            await DownloadAsync("SCP", scpSession, scpLocalPath, scpRemotePath.Text);
        }

        async void buttonFTPDownload_Click(object sender, EventArgs e)
        {
            await DownloadAsync("FTP", ftpSession, ftpLocalPath, ftpRemotePath.Text);
        }

        async Task DownloadAsync(string protocol, IFileTransfer session, TextBox localPath, string remotePath)
        {
            if (session == null)
            {
                LogMessage(protocol, "Connect before transferring files.");
                return;
            }
            if (string.IsNullOrWhiteSpace(remotePath))
            {
                LogMessage(protocol, "Enter a remote file path.");
                return;
            }
            using (var dialog = new SaveFileDialog { FileName = Path.GetFileName(localPath.Text) })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                localPath.Text = dialog.FileName;
                await TransferAsync(protocol, session, dialog.FileName, remotePath, false);
            }
        }

        async Task TransferAsync(string protocol, IFileTransfer session, string localPath, string remotePath, bool upload)
        {
            if (session == null)
            {
                LogMessage(protocol, "Connect before transferring files.");
                return;
            }
            if (string.IsNullOrWhiteSpace(localPath) || string.IsNullOrWhiteSpace(remotePath))
            {
                LogMessage(protocol, "Enter both local and remote file paths.");
                return;
            }
            try
            {
                if (upload)
                {
                    LogMessage(protocol, "Uploading " + localPath + " to " + remotePath);
                    await session.UploadAsync(localPath, remotePath, lifetime.Token);
                }
                else
                {
                    LogMessage(protocol, "Downloading " + remotePath + " to " + localPath);
                    await session.DownloadAsync(remotePath, localPath, lifetime.Token);
                }
                LogMessage(protocol, "Transfer completed.");
            }
            catch (Exception ex)
            {
                LogMessage(protocol, "Transfer failed: " + ex.Message);
            }
        }

        static string Required(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(fieldName + " is required.");
            return value.Trim();
        }

        static int ReadPort(TextBox portField, string protocol)
        {
            int port;
            if (!int.TryParse(portField.Text, out port) || port < 1 || port > 65535)
                throw new ArgumentException(protocol + " port must be between 1 and 65535.");
            return port;
        }

        private void LogMessage(string protocol, string message)
        {
            if (closing) return;
            string logEntry = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + protocol + ": " + message + "\r\n";
            switch (protocol)
            {
                case "SSH": textBoxSSHLog.AppendText(logEntry); break;
                case "Telnet": textBoxTelnetLog.AppendText(logEntry); break;
                case "SCP": textBoxSCPLog.AppendText(logEntry); break;
                case "FTP": textBoxFTPLog.AppendText(logEntry); break;
            }
        }

        void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;
            lifetime.Cancel();
            DisposeSession(sshSession);
            DisposeSession(telnetSession);
            DisposeSession(scpSession);
            DisposeSession(ftpSession);
            lifetime.Dispose();
        }

        static void DisposeSession(IDisposable session)
        {
            if (session != null) session.Dispose();
        }
    }
}
