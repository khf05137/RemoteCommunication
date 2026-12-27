using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common.Net.Providers;

namespace ProtocolTestApp
{
    partial class __formdesigner_disabler__ { };

    partial class Form1
    {
        IRemoteShell telnetSession;
        TextBox telnetCommand;

        void InitializeTestControls_Telnet()
        {
            ResizeProtocolTab(tabPageTelnet, groupBoxTelnetSettings, groupBoxTelnetLog, textBoxTelnetLog, 214);

            labelTelnetLoginPrompt.Text = "Shell Prompt:";

            telnetCommand = AddTextBox(tabPageTelnet, "Command:", 12, 174, 730);
            AddButton(tabPageTelnet, "Run", 845, 172, 90, buttonTelnetRun_Click);

            buttonTelnetDisconnect.Enabled = false;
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

        async void buttonTelnetRun_Click(object sender, EventArgs e)
        {
            await RunCommandAsync("Telnet", telnetSession, telnetCommand.Text);
        }

        void buttonTelnetDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectShell("Telnet", ref telnetSession, buttonTelnetConnect, buttonTelnetDisconnect);
        }

        void Form1_FormClosing_Telnet()
        {
            DisposeSession(telnetSession);
        }
    }
}
