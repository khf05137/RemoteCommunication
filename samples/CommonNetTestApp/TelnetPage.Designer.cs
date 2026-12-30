namespace CommonNetTestApp
{
    partial class TelnetPage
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
            this.lblLoginPrompt = new System.Windows.Forms.Label();
            this.txtLoginPrompt = new System.Windows.Forms.TextBox();
            this.cmdPanel = new System.Windows.Forms.TableLayoutPanel();
            this.txtCommand = new System.Windows.Forms.TextBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.btnExecute = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.layoutControl.SuspendLayout();
            this.grpConnection.SuspendLayout();
            this.tblConnection.SuspendLayout();
            this.cmdPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.ColumnCount = 1;
            this.layoutControl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutControl.Controls.Add(this.grpConnection, 0, 0);
            this.layoutControl.Controls.Add(this.cmdPanel, 0, 1);
            this.layoutControl.Controls.Add(this.txtOutput, 0, 2);
            this.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.RowCount = 3;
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
            this.tblConnection.Controls.Add(this.lblLoginPrompt, 0, 4);
            this.tblConnection.Controls.Add(this.txtLoginPrompt, 1, 4);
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
            this.numPort.Value = new decimal(new int[] { 23, 0, 0, 0 });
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
            // lblLoginPrompt
            // 
            this.lblLoginPrompt.AutoSize = true;
            this.lblLoginPrompt.Location = new System.Drawing.Point(3, 118);
            this.lblLoginPrompt.Name = "lblLoginPrompt";
            this.lblLoginPrompt.Size = new System.Drawing.Size(79, 12);
            this.lblLoginPrompt.TabIndex = 8;
            this.lblLoginPrompt.Text = "ログインプロンプト";
            // 
            // txtLoginPrompt
            // 
            this.txtLoginPrompt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLoginPrompt.Location = new System.Drawing.Point(110, 115);
            this.txtLoginPrompt.Name = "txtLoginPrompt";
            this.txtLoginPrompt.Size = new System.Drawing.Size(400, 19);
            this.txtLoginPrompt.TabIndex = 9;
            this.txtLoginPrompt.Text = "$";
            // 
            // cmdPanel
            // 
            this.cmdPanel.ColumnCount = 5;
            this.cmdPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cmdPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cmdPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cmdPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cmdPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cmdPanel.Controls.Add(this.txtCommand, 0, 0);
            this.cmdPanel.Controls.Add(this.lblTimeout, 1, 0);
            this.cmdPanel.Controls.Add(this.numTimeout, 2, 0);
            this.cmdPanel.Controls.Add(this.btnExecute, 3, 0);
            this.cmdPanel.Controls.Add(this.btnCancel, 4, 0);
            this.cmdPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmdPanel.Location = new System.Drawing.Point(3, 164);
            this.cmdPanel.Name = "cmdPanel";
            this.cmdPanel.RowCount = 1;
            this.cmdPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cmdPanel.Size = new System.Drawing.Size(864, 31);
            this.cmdPanel.TabIndex = 1;
            // 
            // txtCommand
            // 
            this.txtCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCommand.Location = new System.Drawing.Point(3, 3);
            this.txtCommand.Name = "txtCommand";
            this.txtCommand.Size = new System.Drawing.Size(640, 19);
            this.txtCommand.TabIndex = 0;
            // 
            // lblTimeout
            // 
            this.lblTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(560, 8);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(115, 12);
            this.lblTimeout.TabIndex = 1;
            this.lblTimeout.Text = "コマンド制限時間 (ms)";
            // 
            // numTimeout
            // 
            this.numTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numTimeout.Location = new System.Drawing.Point(679, 4);
            this.numTimeout.Maximum = new decimal(new int[] { 300000, 0, 0, 0 });
            this.numTimeout.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(70, 19);
            this.numTimeout.TabIndex = 2;
            this.numTimeout.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            // 
            // btnExecute
            // 
            this.btnExecute.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnExecute.Location = new System.Drawing.Point(755, 3);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new System.Drawing.Size(45, 25);
            this.btnExecute.TabIndex = 3;
            this.btnExecute.Text = "実行";
            this.btnExecute.UseVisualStyleBackColor = true;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(806, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(55, 25);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "キャンセル";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtOutput
            // 
            this.txtOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOutput.Location = new System.Drawing.Point(3, 201);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOutput.Size = new System.Drawing.Size(864, 425);
            this.txtOutput.TabIndex = 2;
            this.txtOutput.WordWrap = false;
            // 
            // TelnetPage
            // 
            this.Controls.Add(this.layoutControl);
            this.Name = "TelnetPage";
            this.Size = new System.Drawing.Size(870, 629);
            this.layoutControl.ResumeLayout(false);
            this.layoutControl.PerformLayout();
            this.grpConnection.ResumeLayout(false);
            this.tblConnection.ResumeLayout(false);
            this.tblConnection.PerformLayout();
            this.cmdPanel.ResumeLayout(false);
            this.cmdPanel.PerformLayout();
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
        private System.Windows.Forms.Label lblLoginPrompt;
        private System.Windows.Forms.TextBox txtLoginPrompt;
        private System.Windows.Forms.TableLayoutPanel cmdPanel;
        private System.Windows.Forms.TextBox txtCommand;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtOutput;
    }
}