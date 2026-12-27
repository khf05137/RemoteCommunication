using System.Drawing;
using System.Windows.Forms;

namespace ProtocolTestApp
{
partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private TabControl tabControl1;
    private TabPage tabPageSSH;
    private TabPage tabPageTelnet;
    private TabPage tabPageSCP;
    private TabPage tabPageFTP;
    private GroupBox groupBoxSSHSettings;
    private Label labelSSHHost;
    private TextBox textBoxSSHHost;
    private Label labelSSHPort;
    private TextBox textBoxSSHPort;
    private Label labelSSHUsername;
    private TextBox textBoxSSHUsername;
    private Label labelSSHPassword;
    private TextBox textBoxSSHPassword;
    private Button buttonSSHConnect;
    private Button buttonSSHDisconnect;
    private Label labelSSHKeyFile;
    private TextBox textBoxSSHKeyFile;
    private ComboBox comboBoxSSHAuthMethod;
    private GroupBox groupBoxSSHLog;
    private TextBox textBoxSSHLog;
    private GroupBox groupBoxTelnetSettings;
    private Label labelTelnetHost;
    private TextBox textBoxTelnetHost;
    private Label labelTelnetPort;
    private TextBox textBoxTelnetPort;
    private Label labelTelnetUsername;
    private TextBox textBoxTelnetUsername;
    private Label labelTelnetPassword;
    private TextBox textBoxTelnetPassword;
    private Button buttonTelnetConnect;
    private Button buttonTelnetDisconnect;
    private Label labelTelnetLoginPrompt;
    private TextBox textBoxTelnetLoginPrompt;
    private GroupBox groupBoxTelnetLog;
    private TextBox textBoxTelnetLog;
    private GroupBox groupBoxSCPSettings;
    private Label labelSCPHost;
    private TextBox textBoxSCPHost;
    private Label labelSCPPort;
    private TextBox textBoxSCPPort;
    private Label labelSCPUsername;
    private TextBox textBoxSCPUsername;
    private Label labelSCPPassword;
    private TextBox textBoxSCPPassword;
    private Button buttonSCPConnect;
    private Button buttonSCPDisconnect;
    private Label labelSCPKeyFile;
    private TextBox textBoxSCPKeyFile;
    private ComboBox comboBoxSCPAuthMethod;
    private GroupBox groupBoxSCPLog;
    private TextBox textBoxSCPLog;
    private GroupBox groupBoxFTPSettings;
    private Label labelFTPHost;
    private TextBox textBoxFTPHost;
    private Label labelFTPPort;
    private TextBox textBoxFTPPort;
    private Label labelFTPUsername;
    private TextBox textBoxFTPUsername;
    private Label labelFTPPassword;
    private TextBox textBoxFTPPassword;
    private Button buttonFTPConnect;
    private Button buttonFTPDisconnect;
    private Label labelFTPKeepAlive;
    private CheckBox checkBoxFTPKeepAlive;
    private GroupBox groupBoxFTPLog;
    private TextBox textBoxFTPLog;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        labelSSHKeyFile = new Label();
        textBoxSSHKeyFile = new TextBox();
        comboBoxSSHAuthMethod = new ComboBox();
        labelTelnetLoginPrompt = new Label();
        textBoxTelnetLoginPrompt = new TextBox();
        labelSCPKeyFile = new Label();
        textBoxSCPKeyFile = new TextBox();
        comboBoxSCPAuthMethod = new ComboBox();
        labelFTPKeepAlive = new Label();
        checkBoxFTPKeepAlive = new CheckBox();
        tabControl1 = new TabControl();
        tabPageSSH = new TabPage();
        groupBoxSSHLog = new GroupBox();
        textBoxSSHLog = new TextBox();
        groupBoxSSHSettings = new GroupBox();
        buttonSSHDisconnect = new Button();
        buttonSSHConnect = new Button();
        labelSSHPassword = new Label();
        textBoxSSHPassword = new TextBox();
        labelSSHUsername = new Label();
        textBoxSSHUsername = new TextBox();
        labelSSHPort = new Label();
        textBoxSSHPort = new TextBox();
        labelSSHHost = new Label();
        textBoxSSHHost = new TextBox();
        tabPageTelnet = new TabPage();
        groupBoxTelnetLog = new GroupBox();
        textBoxTelnetLog = new TextBox();
        groupBoxTelnetSettings = new GroupBox();
        buttonTelnetDisconnect = new Button();
        buttonTelnetConnect = new Button();
        labelTelnetPassword = new Label();
        textBoxTelnetPassword = new TextBox();
        labelTelnetUsername = new Label();
        textBoxTelnetUsername = new TextBox();
        labelTelnetPort = new Label();
        textBoxTelnetPort = new TextBox();
        labelTelnetHost = new Label();
        textBoxTelnetHost = new TextBox();
        tabPageSCP = new TabPage();
        groupBoxSCPLog = new GroupBox();
        textBoxSCPLog = new TextBox();
        groupBoxSCPSettings = new GroupBox();
        buttonSCPDisconnect = new Button();
        buttonSCPConnect = new Button();
        labelSCPPassword = new Label();
        textBoxSCPPassword = new TextBox();
        labelSCPUsername = new Label();
        textBoxSCPUsername = new TextBox();
        labelSCPPort = new Label();
        textBoxSCPPort = new TextBox();
        labelSCPHost = new Label();
        textBoxSCPHost = new TextBox();
        tabPageFTP = new TabPage();
        groupBoxFTPLog = new GroupBox();
        textBoxFTPLog = new TextBox();
        groupBoxFTPSettings = new GroupBox();
        buttonFTPDisconnect = new Button();
        buttonFTPConnect = new Button();
        labelFTPPassword = new Label();
        textBoxFTPPassword = new TextBox();
        labelFTPUsername = new Label();
        textBoxFTPUsername = new TextBox();
        labelFTPPort = new Label();
        textBoxFTPPort = new TextBox();
        labelFTPHost = new Label();
        textBoxFTPHost = new TextBox();
        tabControl1.SuspendLayout();
        tabPageSSH.SuspendLayout();
        groupBoxSSHLog.SuspendLayout();
        groupBoxSSHSettings.SuspendLayout();
        tabPageTelnet.SuspendLayout();
        groupBoxTelnetLog.SuspendLayout();
        groupBoxTelnetSettings.SuspendLayout();
        tabPageSCP.SuspendLayout();
        groupBoxSCPLog.SuspendLayout();
        groupBoxSCPSettings.SuspendLayout();
        tabPageFTP.SuspendLayout();
        groupBoxFTPLog.SuspendLayout();
        groupBoxFTPSettings.SuspendLayout();
        SuspendLayout();
        // 
        // tabControl1
        // 
        tabControl1.Controls.Add(tabPageSSH);
        tabControl1.Controls.Add(tabPageTelnet);
        tabControl1.Controls.Add(tabPageSCP);
        tabControl1.Controls.Add(tabPageFTP);
        tabControl1.Location = new Point(12, 12);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new Size(776, 426);
        tabControl1.TabIndex = 0;
        // 
        // tabPageSSH
        // 
        tabPageSSH.Controls.Add(groupBoxSSHLog);
        tabPageSSH.Controls.Add(groupBoxSSHSettings);
        tabPageSSH.Location = new Point(4, 24);
        tabPageSSH.Name = "tabPageSSH";
        tabPageSSH.Padding = new Padding(3);
        tabPageSSH.Size = new Size(768, 398);
        tabPageSSH.TabIndex = 0;
        tabPageSSH.Text = "SSH";
        tabPageSSH.UseVisualStyleBackColor = true;
        // 
        // groupBoxSSHLog
        // 
        groupBoxSSHLog.Controls.Add(textBoxSSHLog);
        groupBoxSSHLog.Location = new Point(6, 172);
        groupBoxSSHLog.Name = "groupBoxSSHLog";
        groupBoxSSHLog.Size = new Size(756, 220);
        groupBoxSSHLog.TabIndex = 1;
        groupBoxSSHLog.TabStop = false;
        groupBoxSSHLog.Text = "Log";
        // 
        // textBoxSSHLog
        // 
        textBoxSSHLog.Location = new Point(6, 22);
        textBoxSSHLog.Multiline = true;
        textBoxSSHLog.Name = "textBoxSSHLog";
        textBoxSSHLog.ScrollBars = ScrollBars.Vertical;
        textBoxSSHLog.Size = new Size(744, 192);
        textBoxSSHLog.TabIndex = 0;
        // 
        // groupBoxSSHSettings
        // 
        groupBoxSSHSettings.Controls.Add(buttonSSHDisconnect);
        groupBoxSSHSettings.Controls.Add(buttonSSHConnect);
        groupBoxSSHSettings.Controls.Add(labelSSHKeyFile);
        groupBoxSSHSettings.Controls.Add(textBoxSSHKeyFile);
        groupBoxSSHSettings.Controls.Add(comboBoxSSHAuthMethod);
        groupBoxSSHSettings.Controls.Add(labelSSHPassword);
        groupBoxSSHSettings.Controls.Add(textBoxSSHPassword);
        groupBoxSSHSettings.Controls.Add(labelSSHUsername);
        groupBoxSSHSettings.Controls.Add(textBoxSSHUsername);
        groupBoxSSHSettings.Controls.Add(labelSSHPort);
        groupBoxSSHSettings.Controls.Add(textBoxSSHPort);
        groupBoxSSHSettings.Controls.Add(labelSSHHost);
        groupBoxSSHSettings.Controls.Add(textBoxSSHHost);
        groupBoxSSHSettings.Location = new Point(6, 6);
        groupBoxSSHSettings.Name = "groupBoxSSHSettings";
        groupBoxSSHSettings.Size = new Size(756, 160);
        groupBoxSSHSettings.TabIndex = 0;
        groupBoxSSHSettings.TabStop = false;
        groupBoxSSHSettings.Text = "SSH Settings";
        // 
        // buttonSSHDisconnect
        // 
        buttonSSHDisconnect.Location = new Point(672, 124);
        buttonSSHDisconnect.Name = "buttonSSHDisconnect";
        buttonSSHDisconnect.Size = new Size(75, 23);
        buttonSSHDisconnect.TabIndex = 12;
        buttonSSHDisconnect.Text = "Disconnect";
        buttonSSHDisconnect.UseVisualStyleBackColor = true;
        buttonSSHDisconnect.Click += buttonSSHDisconnect_Click;
        // 
        // buttonSSHConnect
        // 
        buttonSSHConnect.Location = new Point(591, 124);
        buttonSSHConnect.Name = "buttonSSHConnect";
        buttonSSHConnect.Size = new Size(75, 23);
        buttonSSHConnect.TabIndex = 11;
        buttonSSHConnect.Text = "Connect";
        buttonSSHConnect.UseVisualStyleBackColor = true;
        buttonSSHConnect.Click += buttonSSHConnect_Click;
        // 
        // labelSSHKeyFile
        // 
        labelSSHKeyFile.AutoSize = true;
        labelSSHKeyFile.Location = new Point(275, 104);
        labelSSHKeyFile.Name = "labelSSHKeyFile";
        labelSSHKeyFile.Size = new Size(53, 15);
        labelSSHKeyFile.TabIndex = 10;
        labelSSHKeyFile.Text = "Key File:";
        // 
        // textBoxSSHKeyFile
        // 
        textBoxSSHKeyFile.Location = new Point(334, 101);
        textBoxSSHKeyFile.Name = "textBoxSSHKeyFile";
        textBoxSSHKeyFile.Size = new Size(200, 23);
        textBoxSSHKeyFile.TabIndex = 9;
        // 
        // comboBoxSSHAuthMethod
        // 
        comboBoxSSHAuthMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSSHAuthMethod.FormattingEnabled = true;
        comboBoxSSHAuthMethod.Items.AddRange(new object[] {
            "Password",
            "Key File"});
        comboBoxSSHAuthMethod.Location = new Point(334, 72);
        comboBoxSSHAuthMethod.Name = "comboBoxSSHAuthMethod";
        comboBoxSSHAuthMethod.Size = new Size(200, 23);
        comboBoxSSHAuthMethod.TabIndex = 8;
        // 
        // labelSSHPassword
        // 
        labelSSHPassword.AutoSize = true;
        labelSSHPassword.Location = new Point(6, 104);
        labelSSHPassword.Name = "labelSSHPassword";
        labelSSHPassword.Size = new Size(57, 15);
        labelSSHPassword.TabIndex = 7;
        labelSSHPassword.Text = "Password:";
        // 
        // textBoxSSHPassword
        // 
        textBoxSSHPassword.Location = new Point(69, 101);
        textBoxSSHPassword.Name = "textBoxSSHPassword";
        textBoxSSHPassword.PasswordChar = '*';
        textBoxSSHPassword.Size = new Size(200, 23);
        textBoxSSHPassword.TabIndex = 6;
        // 
        // labelSSHUsername
        // 
        labelSSHUsername.AutoSize = true;
        labelSSHUsername.Location = new Point(6, 75);
        labelSSHUsername.Name = "labelSSHUsername";
        labelSSHUsername.Size = new Size(63, 15);
        labelSSHUsername.TabIndex = 5;
        labelSSHUsername.Text = "Username:";
        // 
        // textBoxSSHUsername
        // 
        textBoxSSHUsername.Location = new Point(69, 72);
        textBoxSSHUsername.Name = "textBoxSSHUsername";
        textBoxSSHUsername.Size = new Size(200, 23);
        textBoxSSHUsername.TabIndex = 4;
        // 
        // labelSSHPort
        // 
        labelSSHPort.AutoSize = true;
        labelSSHPort.Location = new Point(6, 46);
        labelSSHPort.Name = "labelSSHPort";
        labelSSHPort.Size = new Size(32, 15);
        labelSSHPort.TabIndex = 3;
        labelSSHPort.Text = "Port:";
        // 
        // textBoxSSHPort
        // 
        textBoxSSHPort.Location = new Point(69, 43);
        textBoxSSHPort.Name = "textBoxSSHPort";
        textBoxSSHPort.Size = new Size(200, 23);
        textBoxSSHPort.TabIndex = 2;
        textBoxSSHPort.Text = "22";
        // 
        // labelSSHHost
        // 
        labelSSHHost.AutoSize = true;
        labelSSHHost.Location = new Point(6, 17);
        labelSSHHost.Name = "labelSSHHost";
        labelSSHHost.Size = new Size(38, 15);
        labelSSHHost.TabIndex = 1;
        labelSSHHost.Text = "Host:";
        // 
        // textBoxSSHHost
        // 
        textBoxSSHHost.Location = new Point(69, 14);
        textBoxSSHHost.Name = "textBoxSSHHost";
        textBoxSSHHost.Size = new Size(200, 23);
        textBoxSSHHost.TabIndex = 0;
        textBoxSSHHost.Text = "localhost";
        // 
        // tabPageTelnet
        // 
        tabPageTelnet.Controls.Add(groupBoxTelnetLog);
        tabPageTelnet.Controls.Add(groupBoxTelnetSettings);
        tabPageTelnet.Location = new Point(4, 24);
        tabPageTelnet.Name = "tabPageTelnet";
        tabPageTelnet.Padding = new Padding(3);
        tabPageTelnet.Size = new Size(768, 398);
        tabPageTelnet.TabIndex = 1;
        tabPageTelnet.Text = "Telnet";
        tabPageTelnet.UseVisualStyleBackColor = true;
        // 
        // groupBoxTelnetLog
        // 
        groupBoxTelnetLog.Controls.Add(textBoxTelnetLog);
        groupBoxTelnetLog.Location = new Point(6, 172);
        groupBoxTelnetLog.Name = "groupBoxTelnetLog";
        groupBoxTelnetLog.Size = new Size(756, 220);
        groupBoxTelnetLog.TabIndex = 1;
        groupBoxTelnetLog.TabStop = false;
        groupBoxTelnetLog.Text = "Log";
        // 
        // textBoxTelnetLog
        // 
        textBoxTelnetLog.Location = new Point(6, 22);
        textBoxTelnetLog.Multiline = true;
        textBoxTelnetLog.Name = "textBoxTelnetLog";
        textBoxTelnetLog.ScrollBars = ScrollBars.Vertical;
        textBoxTelnetLog.Size = new Size(744, 192);
        textBoxTelnetLog.TabIndex = 0;
        // 
        // groupBoxTelnetSettings
        // 
        groupBoxTelnetSettings.Controls.Add(buttonTelnetDisconnect);
        groupBoxTelnetSettings.Controls.Add(buttonTelnetConnect);
        groupBoxTelnetSettings.Controls.Add(labelTelnetLoginPrompt);
        groupBoxTelnetSettings.Controls.Add(textBoxTelnetLoginPrompt);
        groupBoxTelnetSettings.Controls.Add(labelTelnetPassword);
        groupBoxTelnetSettings.Controls.Add(textBoxTelnetPassword);
        groupBoxTelnetSettings.Controls.Add(labelTelnetUsername);
        groupBoxTelnetSettings.Controls.Add(textBoxTelnetUsername);
        groupBoxTelnetSettings.Controls.Add(labelTelnetPort);
        groupBoxTelnetSettings.Controls.Add(textBoxTelnetPort);
        groupBoxTelnetSettings.Controls.Add(labelTelnetHost);
        groupBoxTelnetSettings.Controls.Add(textBoxTelnetHost);
        groupBoxTelnetSettings.Location = new Point(6, 6);
        groupBoxTelnetSettings.Name = "groupBoxTelnetSettings";
        groupBoxTelnetSettings.Size = new Size(756, 160);
        groupBoxTelnetSettings.TabIndex = 0;
        groupBoxTelnetSettings.TabStop = false;
        groupBoxTelnetSettings.Text = "Telnet Settings";
        // 
        // buttonTelnetDisconnect
        // 
        buttonTelnetDisconnect.Location = new Point(672, 124);
        buttonTelnetDisconnect.Name = "buttonTelnetDisconnect";
        buttonTelnetDisconnect.Size = new Size(75, 23);
        buttonTelnetDisconnect.TabIndex = 10;
        buttonTelnetDisconnect.Text = "Disconnect";
        buttonTelnetDisconnect.UseVisualStyleBackColor = true;
        buttonTelnetDisconnect.Click += buttonTelnetDisconnect_Click;
        // 
        // buttonTelnetConnect
        // 
        buttonTelnetConnect.Location = new Point(591, 124);
        buttonTelnetConnect.Name = "buttonTelnetConnect";
        buttonTelnetConnect.Size = new Size(75, 23);
        buttonTelnetConnect.TabIndex = 9;
        buttonTelnetConnect.Text = "Connect";
        buttonTelnetConnect.UseVisualStyleBackColor = true;
        buttonTelnetConnect.Click += buttonTelnetConnect_Click;
        // 
        // labelTelnetLoginPrompt
        // 
        labelTelnetLoginPrompt.AutoSize = true;
        labelTelnetLoginPrompt.Location = new Point(275, 104);
        labelTelnetLoginPrompt.Name = "labelTelnetLoginPrompt";
        labelTelnetLoginPrompt.Size = new Size(83, 15);
        labelTelnetLoginPrompt.TabIndex = 8;
        labelTelnetLoginPrompt.Text = "Login Prompt:";
        // 
        // textBoxTelnetLoginPrompt
        // 
        textBoxTelnetLoginPrompt.Location = new Point(364, 101);
        textBoxTelnetLoginPrompt.Name = "textBoxTelnetLoginPrompt";
        textBoxTelnetLoginPrompt.Size = new Size(200, 23);
        textBoxTelnetLoginPrompt.TabIndex = 7;
        textBoxTelnetLoginPrompt.Text = "$";
        // 
        // labelTelnetPassword
        // 
        labelTelnetPassword.AutoSize = true;
        labelTelnetPassword.Location = new Point(6, 104);
        labelTelnetPassword.Name = "labelTelnetPassword";
        labelTelnetPassword.Size = new Size(57, 15);
        labelTelnetPassword.TabIndex = 6;
        labelTelnetPassword.Text = "Password:";
        // 
        // textBoxTelnetPassword
        // 
        textBoxTelnetPassword.Location = new Point(69, 101);
        textBoxTelnetPassword.Name = "textBoxTelnetPassword";
        textBoxTelnetPassword.PasswordChar = '*';
        textBoxTelnetPassword.Size = new Size(200, 23);
        textBoxTelnetPassword.TabIndex = 5;
        // 
        // labelTelnetUsername
        // 
        labelTelnetUsername.AutoSize = true;
        labelTelnetUsername.Location = new Point(6, 75);
        labelTelnetUsername.Name = "labelTelnetUsername";
        labelTelnetUsername.Size = new Size(63, 15);
        labelTelnetUsername.TabIndex = 4;
        labelTelnetUsername.Text = "Username:";
        // 
        // textBoxTelnetUsername
        // 
        textBoxTelnetUsername.Location = new Point(69, 72);
        textBoxTelnetUsername.Name = "textBoxTelnetUsername";
        textBoxTelnetUsername.Size = new Size(200, 23);
        textBoxTelnetUsername.TabIndex = 3;
        // 
        // labelTelnetPort
        // 
        labelTelnetPort.AutoSize = true;
        labelTelnetPort.Location = new Point(6, 46);
        labelTelnetPort.Name = "labelTelnetPort";
        labelTelnetPort.Size = new Size(32, 15);
        labelTelnetPort.TabIndex = 2;
        labelTelnetPort.Text = "Port:";
        // 
        // textBoxTelnetPort
        // 
        textBoxTelnetPort.Location = new Point(69, 43);
        textBoxTelnetPort.Name = "textBoxTelnetPort";
        textBoxTelnetPort.Size = new Size(200, 23);
        textBoxTelnetPort.TabIndex = 1;
        textBoxTelnetPort.Text = "23";
        // 
        // labelTelnetHost
        // 
        labelTelnetHost.AutoSize = true;
        labelTelnetHost.Location = new Point(6, 17);
        labelTelnetHost.Name = "labelTelnetHost";
        labelTelnetHost.Size = new Size(38, 15);
        labelTelnetHost.TabIndex = 0;
        labelTelnetHost.Text = "Host:";
        // 
        // textBoxTelnetHost
        // 
        textBoxTelnetHost.Location = new Point(69, 14);
        textBoxTelnetHost.Name = "textBoxTelnetHost";
        textBoxTelnetHost.Size = new Size(200, 23);
        textBoxTelnetHost.TabIndex = 0;
        textBoxTelnetHost.Text = "localhost";
        // 
        // tabPageSCP
        // 
        tabPageSCP.Controls.Add(groupBoxSCPLog);
        tabPageSCP.Controls.Add(groupBoxSCPSettings);
        tabPageSCP.Location = new Point(4, 24);
        tabPageSCP.Name = "tabPageSCP";
        tabPageSCP.Padding = new Padding(3);
        tabPageSCP.Size = new Size(768, 398);
        tabPageSCP.TabIndex = 2;
        tabPageSCP.Text = "SCP";
        tabPageSCP.UseVisualStyleBackColor = true;
        // 
        // groupBoxSCPLog
        // 
        groupBoxSCPLog.Controls.Add(textBoxSCPLog);
        groupBoxSCPLog.Location = new Point(6, 172);
        groupBoxSCPLog.Name = "groupBoxSCPLog";
        groupBoxSCPLog.Size = new Size(756, 220);
        groupBoxSCPLog.TabIndex = 1;
        groupBoxSCPLog.TabStop = false;
        groupBoxSCPLog.Text = "Log";
        // 
        // textBoxSCPLog
        // 
        textBoxSCPLog.Location = new Point(6, 22);
        textBoxSCPLog.Multiline = true;
        textBoxSCPLog.Name = "textBoxSCPLog";
        textBoxSCPLog.ScrollBars = ScrollBars.Vertical;
        textBoxSCPLog.Size = new Size(744, 192);
        textBoxSCPLog.TabIndex = 0;
        // 
        // groupBoxSCPSettings
        // 
        groupBoxSCPSettings.Controls.Add(buttonSCPDisconnect);
        groupBoxSCPSettings.Controls.Add(buttonSCPConnect);
        groupBoxSCPSettings.Controls.Add(labelSCPKeyFile);
        groupBoxSCPSettings.Controls.Add(textBoxSCPKeyFile);
        groupBoxSCPSettings.Controls.Add(comboBoxSCPAuthMethod);
        groupBoxSCPSettings.Controls.Add(labelSCPPassword);
        groupBoxSCPSettings.Controls.Add(textBoxSCPPassword);
        groupBoxSCPSettings.Controls.Add(labelSCPUsername);
        groupBoxSCPSettings.Controls.Add(textBoxSCPUsername);
        groupBoxSCPSettings.Controls.Add(labelSCPPort);
        groupBoxSCPSettings.Controls.Add(textBoxSCPPort);
        groupBoxSCPSettings.Controls.Add(labelSCPHost);
        groupBoxSCPSettings.Controls.Add(textBoxSCPHost);
        groupBoxSCPSettings.Location = new Point(6, 6);
        groupBoxSCPSettings.Name = "groupBoxSCPSettings";
        groupBoxSCPSettings.Size = new Size(756, 160);
        groupBoxSCPSettings.TabIndex = 0;
        groupBoxSCPSettings.TabStop = false;
        groupBoxSCPSettings.Text = "SCP Settings";
        // 
        // buttonSCPDisconnect
        // 
        buttonSCPDisconnect.Location = new Point(672, 124);
        buttonSCPDisconnect.Name = "buttonSCPDisconnect";
        buttonSCPDisconnect.Size = new Size(75, 23);
        buttonSCPDisconnect.TabIndex = 12;
        buttonSCPDisconnect.Text = "Disconnect";
        buttonSCPDisconnect.UseVisualStyleBackColor = true;
        buttonSCPDisconnect.Click += buttonSCPDisconnect_Click;
        // 
        // buttonSCPConnect
        // 
        buttonSCPConnect.Location = new Point(591, 124);
        buttonSCPConnect.Name = "buttonSCPConnect";
        buttonSCPConnect.Size = new Size(75, 23);
        buttonSCPConnect.TabIndex = 11;
        buttonSCPConnect.Text = "Connect";
        buttonSCPConnect.UseVisualStyleBackColor = true;
        buttonSCPConnect.Click += buttonSCPConnect_Click;
        // 
        // labelSCPKeyFile
        // 
        labelSCPKeyFile.AutoSize = true;
        labelSCPKeyFile.Location = new Point(275, 104);
        labelSCPKeyFile.Name = "labelSCPKeyFile";
        labelSCPKeyFile.Size = new Size(53, 15);
        labelSCPKeyFile.TabIndex = 10;
        labelSCPKeyFile.Text = "Key File:";
        // 
        // textBoxSCPKeyFile
        // 
        textBoxSCPKeyFile.Location = new Point(334, 101);
        textBoxSCPKeyFile.Name = "textBoxSCPKeyFile";
        textBoxSCPKeyFile.Size = new Size(200, 23);
        textBoxSCPKeyFile.TabIndex = 9;
        // 
        // comboBoxSCPAuthMethod
        // 
        comboBoxSCPAuthMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSCPAuthMethod.FormattingEnabled = true;
        comboBoxSCPAuthMethod.Items.AddRange(new object[] {
            "Password",
            "Key File"});
        comboBoxSCPAuthMethod.Location = new Point(334, 72);
        comboBoxSCPAuthMethod.Name = "comboBoxSCPAuthMethod";
        comboBoxSCPAuthMethod.Size = new Size(200, 23);
        comboBoxSCPAuthMethod.TabIndex = 8;
        // 
        // labelSCPPassword
        // 
        labelSCPPassword.AutoSize = true;
        labelSCPPassword.Location = new Point(6, 104);
        labelSCPPassword.Name = "labelSCPPassword";
        labelSCPPassword.Size = new Size(57, 15);
        labelSCPPassword.TabIndex = 7;
        labelSCPPassword.Text = "Password:";
        // 
        // textBoxSCPPassword
        // 
        textBoxSCPPassword.Location = new Point(69, 101);
        textBoxSCPPassword.Name = "textBoxSCPPassword";
        textBoxSCPPassword.PasswordChar = '*';
        textBoxSCPPassword.Size = new Size(200, 23);
        textBoxSCPPassword.TabIndex = 6;
        // 
        // labelSCPUsername
        // 
        labelSCPUsername.AutoSize = true;
        labelSCPUsername.Location = new Point(6, 75);
        labelSCPUsername.Name = "labelSCPUsername";
        labelSCPUsername.Size = new Size(63, 15);
        labelSCPUsername.TabIndex = 5;
        labelSCPUsername.Text = "Username:";
        // 
        // textBoxSCPUsername
        // 
        textBoxSCPUsername.Location = new Point(69, 72);
        textBoxSCPUsername.Name = "textBoxSCPUsername";
        textBoxSCPUsername.Size = new Size(200, 23);
        textBoxSCPUsername.TabIndex = 4;
        // 
        // labelSCPPort
        // 
        labelSCPPort.AutoSize = true;
        labelSCPPort.Location = new Point(6, 46);
        labelSCPPort.Name = "labelSCPPort";
        labelSCPPort.Size = new Size(32, 15);
        labelSCPPort.TabIndex = 3;
        labelSCPPort.Text = "Port:";
        // 
        // textBoxSCPPort
        // 
        textBoxSCPPort.Location = new Point(69, 43);
        textBoxSCPPort.Name = "textBoxSCPPort";
        textBoxSCPPort.Size = new Size(200, 23);
        textBoxSCPPort.TabIndex = 2;
        textBoxSCPPort.Text = "22";
        // 
        // labelSCPHost
        // 
        labelSCPHost.AutoSize = true;
        labelSCPHost.Location = new Point(6, 17);
        labelSCPHost.Name = "labelSCPHost";
        labelSCPHost.Size = new Size(38, 15);
        labelSCPHost.TabIndex = 1;
        labelSCPHost.Text = "Host:";
        // 
        // textBoxSCPHost
        // 
        textBoxSCPHost.Location = new Point(69, 14);
        textBoxSCPHost.Name = "textBoxSCPHost";
        textBoxSCPHost.Size = new Size(200, 23);
        textBoxSCPHost.TabIndex = 0;
        textBoxSCPHost.Text = "localhost";
        // 
        // tabPageFTP
        // 
        tabPageFTP.Controls.Add(groupBoxFTPLog);
        tabPageFTP.Controls.Add(groupBoxFTPSettings);
        tabPageFTP.Location = new Point(4, 24);
        tabPageFTP.Name = "tabPageFTP";
        tabPageFTP.Padding = new Padding(3);
        tabPageFTP.Size = new Size(768, 398);
        tabPageFTP.TabIndex = 3;
        tabPageFTP.Text = "FTP";
        tabPageFTP.UseVisualStyleBackColor = true;
        // 
        // groupBoxFTPLog
        // 
        groupBoxFTPLog.Controls.Add(textBoxFTPLog);
        groupBoxFTPLog.Location = new Point(6, 172);
        groupBoxFTPLog.Name = "groupBoxFTPLog";
        groupBoxFTPLog.Size = new Size(756, 220);
        groupBoxFTPLog.TabIndex = 1;
        groupBoxFTPLog.TabStop = false;
        groupBoxFTPLog.Text = "Log";
        // 
        // textBoxFTPLog
        // 
        textBoxFTPLog.Location = new Point(6, 22);
        textBoxFTPLog.Multiline = true;
        textBoxFTPLog.Name = "textBoxFTPLog";
        textBoxFTPLog.ScrollBars = ScrollBars.Vertical;
        textBoxFTPLog.Size = new Size(744, 192);
        textBoxFTPLog.TabIndex = 0;
        // 
        // groupBoxFTPSettings
        // 
        groupBoxFTPSettings.Controls.Add(buttonFTPDisconnect);
        groupBoxFTPSettings.Controls.Add(buttonFTPConnect);
        groupBoxFTPSettings.Controls.Add(labelFTPKeepAlive);
        groupBoxFTPSettings.Controls.Add(checkBoxFTPKeepAlive);
        groupBoxFTPSettings.Controls.Add(labelFTPPassword);
        groupBoxFTPSettings.Controls.Add(textBoxFTPPassword);
        groupBoxFTPSettings.Controls.Add(labelFTPUsername);
        groupBoxFTPSettings.Controls.Add(textBoxFTPUsername);
        groupBoxFTPSettings.Controls.Add(labelFTPPort);
        groupBoxFTPSettings.Controls.Add(textBoxFTPPort);
        groupBoxFTPSettings.Controls.Add(labelFTPHost);
        groupBoxFTPSettings.Controls.Add(textBoxFTPHost);
        groupBoxFTPSettings.Location = new Point(6, 6);
        groupBoxFTPSettings.Name = "groupBoxFTPSettings";
        groupBoxFTPSettings.Size = new Size(756, 160);
        groupBoxFTPSettings.TabIndex = 0;
        groupBoxFTPSettings.TabStop = false;
        groupBoxFTPSettings.Text = "FTP Settings";
        // 
        // buttonFTPDisconnect
        // 
        buttonFTPDisconnect.Location = new Point(672, 124);
        buttonFTPDisconnect.Name = "buttonFTPDisconnect";
        buttonFTPDisconnect.Size = new Size(75, 23);
        buttonFTPDisconnect.TabIndex = 10;
        buttonFTPDisconnect.Text = "Disconnect";
        buttonFTPDisconnect.UseVisualStyleBackColor = true;
        buttonFTPDisconnect.Click += buttonFTPDisconnect_Click;
        // 
        // buttonFTPConnect
        // 
        buttonFTPConnect.Location = new Point(591, 124);
        buttonFTPConnect.Name = "buttonFTPConnect";
        buttonFTPConnect.Size = new Size(75, 23);
        buttonFTPConnect.TabIndex = 9;
        buttonFTPConnect.Text = "Connect";
        buttonFTPConnect.UseVisualStyleBackColor = true;
        buttonFTPConnect.Click += buttonFTPConnect_Click;
        // 
        // labelFTPKeepAlive
        // 
        labelFTPKeepAlive.AutoSize = true;
        labelFTPKeepAlive.Location = new Point(275, 104);
        labelFTPKeepAlive.Name = "labelFTPKeepAlive";
        labelFTPKeepAlive.Size = new Size(69, 15);
        labelFTPKeepAlive.TabIndex = 8;
        labelFTPKeepAlive.Text = "Keep Alive:";
        // 
        // checkBoxFTPKeepAlive
        // 
        checkBoxFTPKeepAlive.AutoSize = true;
        checkBoxFTPKeepAlive.Location = new Point(350, 105);
        checkBoxFTPKeepAlive.Name = "checkBoxFTPKeepAlive";
        checkBoxFTPKeepAlive.Size = new Size(15, 14);
        checkBoxFTPKeepAlive.TabIndex = 7;
        checkBoxFTPKeepAlive.UseVisualStyleBackColor = true;
        checkBoxFTPKeepAlive.Checked = true;
        // 
        // labelFTPPassword
        // 
        labelFTPPassword.AutoSize = true;
        labelFTPPassword.Location = new Point(6, 104);
        labelFTPPassword.Name = "labelFTPPassword";
        labelFTPPassword.Size = new Size(57, 15);
        labelFTPPassword.TabIndex = 6;
        labelFTPPassword.Text = "Password:";
        // 
        // textBoxFTPPassword
        // 
        textBoxFTPPassword.Location = new Point(69, 101);
        textBoxFTPPassword.Name = "textBoxFTPPassword";
        textBoxFTPPassword.PasswordChar = '*';
        textBoxFTPPassword.Size = new Size(200, 23);
        textBoxFTPPassword.TabIndex = 5;
        // 
        // labelFTPUsername
        // 
        labelFTPUsername.AutoSize = true;
        labelFTPUsername.Location = new Point(6, 75);
        labelFTPUsername.Name = "labelFTPUsername";
        labelFTPUsername.Size = new Size(63, 15);
        labelFTPUsername.TabIndex = 4;
        labelFTPUsername.Text = "Username:";
        // 
        // textBoxFTPUsername
        // 
        textBoxFTPUsername.Location = new Point(69, 72);
        textBoxFTPUsername.Name = "textBoxFTPUsername";
        textBoxFTPUsername.Size = new Size(200, 23);
        textBoxFTPUsername.TabIndex = 3;
        // 
        // labelFTPPort
        // 
        labelFTPPort.AutoSize = true;
        labelFTPPort.Location = new Point(6, 46);
        labelFTPPort.Name = "labelFTPPort";
        labelFTPPort.Size = new Size(32, 15);
        labelFTPPort.TabIndex = 2;
        labelFTPPort.Text = "Port:";
        // 
        // textBoxFTPPort
        // 
        textBoxFTPPort.Location = new Point(69, 43);
        textBoxFTPPort.Name = "textBoxFTPPort";
        textBoxFTPPort.Size = new Size(200, 23);
        textBoxFTPPort.TabIndex = 1;
        textBoxFTPPort.Text = "21";
        // 
        // labelFTPHost
        // 
        labelFTPHost.AutoSize = true;
        labelFTPHost.Location = new Point(6, 17);
        labelFTPHost.Name = "labelFTPHost";
        labelFTPHost.Size = new Size(38, 15);
        labelFTPHost.TabIndex = 0;
        labelFTPHost.Text = "Host:";
        // 
        // textBoxFTPHost
        // 
        textBoxFTPHost.Location = new Point(69, 14);
        textBoxFTPHost.Name = "textBoxFTPHost";
        textBoxFTPHost.Size = new Size(200, 23);
        textBoxFTPHost.TabIndex = 0;
        textBoxFTPHost.Text = "localhost";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(tabControl1);
        Name = "Form1";
        Text = "Protocol Test Application";
        tabControl1.ResumeLayout(false);
        tabPageSSH.ResumeLayout(false);
        groupBoxSSHLog.ResumeLayout(false);
        groupBoxSSHLog.PerformLayout();
        groupBoxSSHSettings.ResumeLayout(false);
        groupBoxSSHSettings.PerformLayout();
        tabPageTelnet.ResumeLayout(false);
        groupBoxTelnetLog.ResumeLayout(false);
        groupBoxTelnetLog.PerformLayout();
        groupBoxTelnetSettings.ResumeLayout(false);
        groupBoxTelnetSettings.PerformLayout();
        tabPageSCP.ResumeLayout(false);
        groupBoxSCPLog.ResumeLayout(false);
        groupBoxSCPLog.PerformLayout();
        groupBoxSCPSettings.ResumeLayout(false);
        groupBoxSCPSettings.PerformLayout();
        tabPageFTP.ResumeLayout(false);
        groupBoxFTPLog.ResumeLayout(false);
        groupBoxFTPLog.PerformLayout();
        groupBoxFTPSettings.ResumeLayout(false);
        groupBoxFTPSettings.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
}
