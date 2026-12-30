namespace CommonNetTestApp
{
    partial class ScpPage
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
            this.layoutControl = new System.Windows.Forms.TableLayoutPanel();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.tblConnection = new System.Windows.Forms.TableLayoutPanel();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblHostKey = new System.Windows.Forms.Label();
            this.txtHostKey = new System.Windows.Forms.TextBox();
            this.filePanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblLocal = new System.Windows.Forms.Label();
            this.txtLocal = new System.Windows.Forms.TextBox();
            this.btnBrowseLocal = new System.Windows.Forms.Button();
            this.lblRemote = new System.Windows.Forms.Label();
            this.txtRemote = new System.Windows.Forms.TextBox();
            this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.layoutControl.SuspendLayout();
            this.grpConnection.SuspendLayout();
            this.tblConnection.SuspendLayout();
            this.filePanel.SuspendLayout();
            this.actionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.ColumnCount = 1;
            this.layoutControl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutControl.Controls.Add(this.grpConnection, 0, 0);
            this.layoutControl.Controls.Add(this.filePanel, 0, 1);
            this.layoutControl.Controls.Add(this.actionPanel, 0, 2);
            this.layoutControl.Controls.Add(this.txtLog, 0, 3);
            this.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.RowCount = 4;
            this.layoutControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layoutControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutControl.Size = new System.Drawing.Size(870, 629);
            this.layoutControl.TabIndex = 0;
            // 
            // grpConnection
            // 
            this.grpConnection.Controls.Add(this.tblConnection);
            this.grpConnection.Location = new System.Drawing.Point(3, 3);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(620, 155);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "接続設定";
            // 
            // tblConnection
            // 
            this.tblConnection.ColumnCount = 2;
            this.tblConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblConnection.Controls.Add(this.lblHost, 0, 0);
            this.tblConnection.Controls.Add(this.txtHost, 1, 0);
            this.tblConnection.Controls.Add(this.lblPort, 0, 1);
            this.tblConnection.Controls.Add(this.numPort, 1, 1);
            this.tblConnection.Controls.Add(this.lblUser, 0, 2);
            this.tblConnection.Controls.Add(this.txtUser, 1, 2);
            this.tblConnection.Controls.Add(this.lblPassword, 0, 3);
            this.tblConnection.Controls.Add(this.txtPassword, 1, 3);
            this.tblConnection.Controls.Add(this.lblHostKey, 0, 4);
            this.tblConnection.Controls.Add(this.txtHostKey, 1, 4);
            this.tblConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblConnection.Location = new System.Drawing.Point(3, 16);
            this.tblConnection.Name = "tblConnection";
            this.tblConnection.RowCount = 5;
            this.tblConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblConnection.Size = new System.Drawing.Size(614, 136);
            this.tblConnection.TabIndex = 0;
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(3, 6);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(31, 12);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "ホスト";
            // 
            // txtHost
            // 
            this.txtHost.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHost.Location = new System.Drawing.Point(110, 3);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(400, 19);
            this.txtHost.TabIndex = 1;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(3, 34);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(31, 12);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "ポート";
            // 
            // numPort
            // 
            this.numPort.Location = new System.Drawing.Point(110, 30);
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(100, 21);
            this.numPort.TabIndex = 3;
            this.numPort.Value = new decimal(new int[] { 22, 0, 0, 0 });
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(3, 62);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(49, 12);
            this.lblUser.TabIndex = 4;
            this.lblUser.Text = "ユーザー";
            // 
            // txtUser
            // 
            this.txtUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUser.Location = new System.Drawing.Point(110, 59);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(400, 19);
            this.txtUser.TabIndex = 5;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(3, 90);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(55, 12);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "パスワード";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Location = new System.Drawing.Point(110, 87);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(400, 19);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblHostKey
            // 
            this.lblHostKey.AutoSize = true;
            this.lblHostKey.Location = new System.Drawing.Point(3, 118);
            this.lblHostKey.Name = "lblHostKey";
            this.lblHostKey.Size = new System.Drawing.Size(103, 12);
            this.lblHostKey.TabIndex = 8;
            this.lblHostKey.Text = "HostKey (SHA256)";
            // 
            // txtHostKey
            // 
            this.txtHostKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHostKey.Location = new System.Drawing.Point(110, 115);
            this.txtHostKey.Name = "txtHostKey";
            this.txtHostKey.Size = new System.Drawing.Size(400, 19);
            this.txtHostKey.TabIndex = 9;
            // 
            // filePanel
            // 
            this.filePanel.ColumnCount = 3;
            this.filePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filePanel.Controls.Add(this.lblLocal, 0, 0);
            this.filePanel.Controls.Add(this.txtLocal, 1, 0);
            this.filePanel.Controls.Add(this.btnBrowseLocal, 2, 0);
            this.filePanel.Controls.Add(this.lblRemote, 0, 1);
            this.filePanel.Controls.Add(this.txtRemote, 1, 1);
            this.filePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filePanel.Location = new System.Drawing.Point(3, 164);
            this.filePanel.Name = "filePanel";
            this.filePanel.RowCount = 2;
            this.filePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filePanel.Size = new System.Drawing.Size(864, 55);
            this.filePanel.TabIndex = 1;
            // 
            // lblLocal
            // 
            this.lblLocal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLocal.AutoSize = true;
            this.lblLocal.Location = new System.Drawing.Point(3, 6);
            this.lblLocal.Name = "lblLocal";
            this.lblLocal.Size = new System.Drawing.Size(79, 12);
            this.lblLocal.TabIndex = 0;
            this.lblLocal.Text = "ローカルファイル";
            // 
            // txtLocal
            // 
            this.txtLocal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLocal.Location = new System.Drawing.Point(110, 3);
            this.txtLocal.Name = "txtLocal";
            this.txtLocal.Size = new System.Drawing.Size(640, 19);
            this.txtLocal.TabIndex = 1;
            // 
            // btnBrowseLocal
            // 
            this.btnBrowseLocal.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnBrowseLocal.Location = new System.Drawing.Point(756, 2);
            this.btnBrowseLocal.Name = "btnBrowseLocal";
            this.btnBrowseLocal.Size = new System.Drawing.Size(50, 23);
            this.btnBrowseLocal.TabIndex = 2;
            this.btnBrowseLocal.Text = "参照...";
            this.btnBrowseLocal.UseVisualStyleBackColor = true;
            this.btnBrowseLocal.Click += new System.EventHandler(this.btnBrowseLocal_Click);
            // 
            // lblRemote
            // 
            this.lblRemote.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRemote.AutoSize = true;
            this.lblRemote.Location = new System.Drawing.Point(3, 34);
            this.lblRemote.Name = "lblRemote";
            this.lblRemote.Size = new System.Drawing.Size(61, 12);
            this.lblRemote.TabIndex = 3;
            this.lblRemote.Text = "リモートパス";
            // 
            // txtRemote
            // 
            this.txtRemote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemote.Location = new System.Drawing.Point(110, 31);
            this.txtRemote.Name = "txtRemote";
            this.txtRemote.Size = new System.Drawing.Size(640, 19);
            this.txtRemote.TabIndex = 4;
            // 
            // actionPanel
            // 
            this.actionPanel.AutoSize = true;
            this.actionPanel.Controls.Add(this.btnUpload);
            this.actionPanel.Controls.Add(this.btnDownload);
            this.actionPanel.Controls.Add(this.btnCancel);
            this.actionPanel.Controls.Add(this.lblTimeout);
            this.actionPanel.Controls.Add(this.numTimeout);
            this.actionPanel.Location = new System.Drawing.Point(3, 225);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.Size = new System.Drawing.Size(425, 31);
            this.actionPanel.TabIndex = 2;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(3, 3);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(90, 25);
            this.btnUpload.TabIndex = 0;
            this.btnUpload.Text = "アップロード";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(99, 3);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(90, 25);
            this.btnDownload.TabIndex = 1;
            this.btnDownload.Text = "ダウンロード";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(195, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(55, 25);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "キャンセル";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTimeout
            // 
            this.lblTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(256, 8);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(85, 12);
            this.lblTimeout.TabIndex = 3;
            this.lblTimeout.Text = "制限時間 (ms)";
            // 
            // numTimeout
            // 
            this.numTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numTimeout.Location = new System.Drawing.Point(347, 4);
            this.numTimeout.Maximum = new decimal(new int[] { 600000, 0, 0, 0 });
            this.numTimeout.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(70, 19);
            this.numTimeout.TabIndex = 4;
            this.numTimeout.Value = new decimal(new int[] { 30000, 0, 0, 0 });
            // 
            // txtLog
            // 
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Location = new System.Drawing.Point(3, 262);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLog.Size = new System.Drawing.Size(864, 364);
            this.txtLog.TabIndex = 3;
            this.txtLog.WordWrap = false;
            // 
            // ScpPage
            // 
            this.Controls.Add(this.layoutControl);
            this.Name = "ScpPage";
            this.Size = new System.Drawing.Size(870, 629);
            this.layoutControl.ResumeLayout(false);
            this.layoutControl.PerformLayout();
            this.grpConnection.ResumeLayout(false);
            this.tblConnection.ResumeLayout(false);
            this.tblConnection.PerformLayout();
            this.filePanel.ResumeLayout(false);
            this.filePanel.PerformLayout();
            this.actionPanel.ResumeLayout(false);
            this.actionPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutControl;
        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.TableLayoutPanel tblConnection;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblHostKey;
        private System.Windows.Forms.TextBox txtHostKey;
        private System.Windows.Forms.TableLayoutPanel filePanel;
        private System.Windows.Forms.Label lblLocal;
        private System.Windows.Forms.TextBox txtLocal;
        private System.Windows.Forms.Button btnBrowseLocal;
        private System.Windows.Forms.Label lblRemote;
        private System.Windows.Forms.TextBox txtRemote;
        private System.Windows.Forms.FlowLayoutPanel actionPanel;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.TextBox txtLog;
    }
}