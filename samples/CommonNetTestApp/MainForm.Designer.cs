namespace CommonNetTestApp
{
    partial class MainForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のマネージ リソースが必要です。
        /// </summary>
        /// <param name="disposing">マネージ リソースを破棄する場合は true、それ以外の場合は false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナで生成されたコード

        /// <summary>
        /// デザイナ サポートに必要なメソッドです。
        /// このメソッドの内容を
        /// コード エディタで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageSsh = new System.Windows.Forms.TabPage();
            this.sshPage = new CommonNetTestApp.SshPage();
            this.tabPageTelnet = new System.Windows.Forms.TabPage();
            this.telnetPage = new CommonNetTestApp.TelnetPage();
            this.tabPageScp = new System.Windows.Forms.TabPage();
            this.scpPage = new CommonNetTestApp.ScpPage();
            this.tabPageFtp = new System.Windows.Forms.TabPage();
            this.ftpPage = new CommonNetTestApp.FtpPage();
            this.tabControl.SuspendLayout();
            this.tabPageSsh.SuspendLayout();
            this.tabPageTelnet.SuspendLayout();
            this.tabPageScp.SuspendLayout();
            this.tabPageFtp.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageSsh);
            this.tabControl.Controls.Add(this.tabPageTelnet);
            this.tabControl.Controls.Add(this.tabPageScp);
            this.tabControl.Controls.Add(this.tabPageFtp);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(884, 661);
            this.tabControl.TabIndex = 0;
            // 
            // tabPageSsh
            // 
            this.tabPageSsh.Controls.Add(this.sshPage);
            this.tabPageSsh.Location = new System.Drawing.Point(4, 22);
            this.tabPageSsh.Name = "tabPageSsh";
            this.tabPageSsh.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSsh.Size = new System.Drawing.Size(876, 635);
            this.tabPageSsh.TabIndex = 0;
            this.tabPageSsh.Text = "SSH";
            this.tabPageSsh.UseVisualStyleBackColor = true;
            // 
            // sshPage
            // 
            this.sshPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sshPage.Location = new System.Drawing.Point(3, 3);
            this.sshPage.Name = "sshPage";
            this.sshPage.Size = new System.Drawing.Size(870, 629);
            this.sshPage.TabIndex = 0;
            // 
            // tabPageTelnet
            // 
            this.tabPageTelnet.Controls.Add(this.telnetPage);
            this.tabPageTelnet.Location = new System.Drawing.Point(4, 22);
            this.tabPageTelnet.Name = "tabPageTelnet";
            this.tabPageTelnet.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTelnet.Size = new System.Drawing.Size(876, 635);
            this.tabPageTelnet.TabIndex = 1;
            this.tabPageTelnet.Text = "Telnet";
            this.tabPageTelnet.UseVisualStyleBackColor = true;
            // 
            // telnetPage
            // 
            this.telnetPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.telnetPage.Location = new System.Drawing.Point(3, 3);
            this.telnetPage.Name = "telnetPage";
            this.telnetPage.Size = new System.Drawing.Size(870, 629);
            this.telnetPage.TabIndex = 0;
            // 
            // tabPageScp
            // 
            this.tabPageScp.Controls.Add(this.scpPage);
            this.tabPageScp.Location = new System.Drawing.Point(4, 22);
            this.tabPageScp.Name = "tabPageScp";
            this.tabPageScp.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageScp.Size = new System.Drawing.Size(876, 635);
            this.tabPageScp.TabIndex = 2;
            this.tabPageScp.Text = "SCP";
            this.tabPageScp.UseVisualStyleBackColor = true;
            // 
            // scpPage
            // 
            this.scpPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scpPage.Location = new System.Drawing.Point(3, 3);
            this.scpPage.Name = "scpPage";
            this.scpPage.Size = new System.Drawing.Size(870, 629);
            this.scpPage.TabIndex = 0;
            // 
            // tabPageFtp
            // 
            this.tabPageFtp.Controls.Add(this.ftpPage);
            this.tabPageFtp.Location = new System.Drawing.Point(4, 22);
            this.tabPageFtp.Name = "tabPageFtp";
            this.tabPageFtp.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageFtp.Size = new System.Drawing.Size(876, 635);
            this.tabPageFtp.TabIndex = 3;
            this.tabPageFtp.Text = "FTP";
            this.tabPageFtp.UseVisualStyleBackColor = true;
            // 
            // ftpPage
            // 
            this.ftpPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ftpPage.Location = new System.Drawing.Point(3, 3);
            this.ftpPage.Name = "ftpPage";
            this.ftpPage.Size = new System.Drawing.Size(870, 629);
            this.ftpPage.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 661);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Common.Net 通信テスト";
            this.tabControl.ResumeLayout(false);
            this.tabPageSsh.ResumeLayout(false);
            this.tabPageTelnet.ResumeLayout(false);
            this.tabPageScp.ResumeLayout(false);
            this.tabPageFtp.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageSsh;
        private System.Windows.Forms.TabPage tabPageTelnet;
        private System.Windows.Forms.TabPage tabPageScp;
        private System.Windows.Forms.TabPage tabPageFtp;
        private SshPage sshPage;
        private TelnetPage telnetPage;
        private ScpPage scpPage;
        private FtpPage ftpPage;
    }
}