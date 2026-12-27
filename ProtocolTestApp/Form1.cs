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

            InitializeTestControls_SSH();
            InitializeTestControls_Telnet();
            InitializeTestControls_SCP();
            InitializeTestControls_FTP();

            foreach (TextBox log in new[] { textBoxSSHLog, textBoxTelnetLog, textBoxSCPLog, textBoxFTPLog })
                log.ReadOnly = true;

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

        void BrowseLocalFile(TextBox path)
        {
            using (var dialog = new OpenFileDialog { CheckFileExists = true, FileName = path.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) path.Text = dialog.FileName;
            }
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

            Form1_FormClosing_SSH();
            Form1_FormClosing_Telnet();
            Form1_FormClosing_SCP();
            Form1_FormClosing_FTP();

            lifetime.Dispose();
        }

        static void DisposeSession(IDisposable session)
        {
            if (session != null) session.Dispose();
        }
    }
}
