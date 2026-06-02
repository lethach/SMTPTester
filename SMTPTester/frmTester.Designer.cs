namespace SMTPTester
{
    partial class frmTester
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            tabMain = new TabControl();
            tabSmtp = new TabPage();
            txtSmtpLog = new TextBox();
            btnSmtpClearLog = new Button();
            btnSmtpSend = new Button();
            txtBody = new TextBox();
            lblBody = new Label();
            txtSubject = new TextBox();
            lblSubject = new Label();
            txtTo = new TextBox();
            lblTo = new Label();
            txtFrom = new TextBox();
            lblFrom = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            chkEnableSsl = new CheckBox();
            numPort = new NumericUpDown();
            lblPort = new Label();
            txtHost = new TextBox();
            lblHost = new Label();
            tabPop3 = new TabPage();
            txtPopLog = new TextBox();
            btnPopClearLog = new Button();
            btnPopTest = new Button();
            txtPopPassword = new TextBox();
            lblPopPassword = new Label();
            txtPopUsername = new TextBox();
            lblPopUsername = new Label();
            chkPopSsl = new CheckBox();
            numPopPort = new NumericUpDown();
            lblPopPort = new Label();
            txtPopHost = new TextBox();
            lblPopHost = new Label();
            tabImap = new TabPage();
            txtImapLog = new TextBox();
            btnImapClearLog = new Button();
            btnImapTest = new Button();
            txtImapPassword = new TextBox();
            lblImapPassword = new Label();
            txtImapUsername = new TextBox();
            lblImapUsername = new Label();
            chkImapSsl = new CheckBox();
            numImapPort = new NumericUpDown();
            lblImapPort = new Label();
            txtImapHost = new TextBox();
            lblImapHost = new Label();
            tabMain.SuspendLayout();
            tabSmtp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            tabPop3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPopPort).BeginInit();
            tabImap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabSmtp);
            tabMain.Controls.Add(tabPop3);
            tabMain.Controls.Add(tabImap);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(964, 703);
            tabMain.TabIndex = 0;
            // 
            // tabSmtp
            // 
            tabSmtp.Controls.Add(txtSmtpLog);
            tabSmtp.Controls.Add(btnSmtpClearLog);
            tabSmtp.Controls.Add(btnSmtpSend);
            tabSmtp.Controls.Add(txtBody);
            tabSmtp.Controls.Add(lblBody);
            tabSmtp.Controls.Add(txtSubject);
            tabSmtp.Controls.Add(lblSubject);
            tabSmtp.Controls.Add(txtTo);
            tabSmtp.Controls.Add(lblTo);
            tabSmtp.Controls.Add(txtFrom);
            tabSmtp.Controls.Add(lblFrom);
            tabSmtp.Controls.Add(txtPassword);
            tabSmtp.Controls.Add(lblPassword);
            tabSmtp.Controls.Add(txtUsername);
            tabSmtp.Controls.Add(lblUsername);
            tabSmtp.Controls.Add(chkEnableSsl);
            tabSmtp.Controls.Add(numPort);
            tabSmtp.Controls.Add(lblPort);
            tabSmtp.Controls.Add(txtHost);
            tabSmtp.Controls.Add(lblHost);
            tabSmtp.Location = new Point(4, 34);
            tabSmtp.Name = "tabSmtp";
            tabSmtp.Padding = new Padding(3);
            tabSmtp.Size = new Size(956, 665);
            tabSmtp.TabIndex = 0;
            tabSmtp.Text = "SMTP";
            tabSmtp.UseVisualStyleBackColor = true;
            // 
            // txtSmtpLog
            // 
            txtSmtpLog.Location = new Point(18, 464);
            txtSmtpLog.Multiline = true;
            txtSmtpLog.Name = "txtSmtpLog";
            txtSmtpLog.ReadOnly = true;
            txtSmtpLog.ScrollBars = ScrollBars.Both;
            txtSmtpLog.Size = new Size(914, 182);
            txtSmtpLog.TabIndex = 19;
            txtSmtpLog.WordWrap = false;
            // 
            // btnSmtpClearLog
            // 
            btnSmtpClearLog.Location = new Point(318, 410);
            btnSmtpClearLog.Name = "btnSmtpClearLog";
            btnSmtpClearLog.Size = new Size(128, 40);
            btnSmtpClearLog.TabIndex = 18;
            btnSmtpClearLog.Text = "Clear Log";
            btnSmtpClearLog.UseVisualStyleBackColor = true;
            btnSmtpClearLog.Click += btnSmtpClearLog_Click;
            // 
            // btnSmtpSend
            // 
            btnSmtpSend.Location = new Point(138, 410);
            btnSmtpSend.Name = "btnSmtpSend";
            btnSmtpSend.Size = new Size(162, 40);
            btnSmtpSend.TabIndex = 17;
            btnSmtpSend.Text = "Send Test Email";
            btnSmtpSend.UseVisualStyleBackColor = true;
            btnSmtpSend.Click += btnSmtpSend_Click;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(138, 229);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(794, 166);
            txtBody.TabIndex = 16;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(18, 232);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(56, 25);
            lblBody.TabIndex = 15;
            lblBody.Text = "Body:";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(138, 185);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(794, 31);
            txtSubject.TabIndex = 14;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(18, 188);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(71, 25);
            lblSubject.TabIndex = 13;
            lblSubject.Text = "Subject:";
            // 
            // txtTo
            // 
            txtTo.Location = new Point(138, 143);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(794, 31);
            txtTo.TabIndex = 12;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(18, 146);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(33, 25);
            lblTo.TabIndex = 11;
            lblTo.Text = "To:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(138, 101);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(794, 31);
            txtFrom.TabIndex = 10;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(18, 104);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(59, 25);
            lblFrom.TabIndex = 9;
            lblFrom.Text = "From:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(611, 59);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(321, 31);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(514, 62);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(91, 25);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(138, 59);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(360, 31);
            txtUsername.TabIndex = 6;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(18, 62);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(97, 25);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Username:";
            // 
            // chkEnableSsl
            // 
            chkEnableSsl.AutoSize = true;
            chkEnableSsl.Checked = true;
            chkEnableSsl.CheckState = CheckState.Checked;
            chkEnableSsl.Location = new Point(694, 18);
            chkEnableSsl.Name = "chkEnableSsl";
            chkEnableSsl.Size = new Size(116, 29);
            chkEnableSsl.TabIndex = 4;
            chkEnableSsl.Text = "Enable SSL";
            chkEnableSsl.UseVisualStyleBackColor = true;
            // 
            // numPort
            // 
            numPort.Location = new Point(567, 17);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(110, 31);
            numPort.TabIndex = 3;
            numPort.Value = new decimal(new int[] { 587, 0, 0, 0 });
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(514, 20);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(47, 25);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(138, 17);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(360, 31);
            txtHost.TabIndex = 1;
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(18, 20);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(107, 25);
            lblHost.TabIndex = 0;
            lblHost.Text = "SMTP Host:";
            // 
            // tabPop3
            // 
            tabPop3.Controls.Add(txtPopLog);
            tabPop3.Controls.Add(btnPopClearLog);
            tabPop3.Controls.Add(btnPopTest);
            tabPop3.Controls.Add(txtPopPassword);
            tabPop3.Controls.Add(lblPopPassword);
            tabPop3.Controls.Add(txtPopUsername);
            tabPop3.Controls.Add(lblPopUsername);
            tabPop3.Controls.Add(chkPopSsl);
            tabPop3.Controls.Add(numPopPort);
            tabPop3.Controls.Add(lblPopPort);
            tabPop3.Controls.Add(txtPopHost);
            tabPop3.Controls.Add(lblPopHost);
            tabPop3.Location = new Point(4, 34);
            tabPop3.Name = "tabPop3";
            tabPop3.Padding = new Padding(3);
            tabPop3.Size = new Size(956, 665);
            tabPop3.TabIndex = 1;
            tabPop3.Text = "POP3";
            tabPop3.UseVisualStyleBackColor = true;
            // 
            // txtPopLog
            // 
            txtPopLog.Location = new Point(18, 150);
            txtPopLog.Multiline = true;
            txtPopLog.Name = "txtPopLog";
            txtPopLog.ReadOnly = true;
            txtPopLog.ScrollBars = ScrollBars.Both;
            txtPopLog.Size = new Size(914, 496);
            txtPopLog.TabIndex = 11;
            txtPopLog.WordWrap = false;
            // 
            // btnPopClearLog
            // 
            btnPopClearLog.Location = new Point(326, 93);
            btnPopClearLog.Name = "btnPopClearLog";
            btnPopClearLog.Size = new Size(128, 40);
            btnPopClearLog.TabIndex = 10;
            btnPopClearLog.Text = "Clear Log";
            btnPopClearLog.UseVisualStyleBackColor = true;
            btnPopClearLog.Click += btnPopClearLog_Click;
            // 
            // btnPopTest
            // 
            btnPopTest.Location = new Point(138, 93);
            btnPopTest.Name = "btnPopTest";
            btnPopTest.Size = new Size(172, 40);
            btnPopTest.TabIndex = 9;
            btnPopTest.Text = "Test POP3 Login";
            btnPopTest.UseVisualStyleBackColor = true;
            btnPopTest.Click += btnPopTest_Click;
            // 
            // txtPopPassword
            // 
            txtPopPassword.Location = new Point(611, 51);
            txtPopPassword.Name = "txtPopPassword";
            txtPopPassword.Size = new Size(321, 31);
            txtPopPassword.TabIndex = 8;
            txtPopPassword.UseSystemPasswordChar = true;
            // 
            // lblPopPassword
            // 
            lblPopPassword.AutoSize = true;
            lblPopPassword.Location = new Point(514, 54);
            lblPopPassword.Name = "lblPopPassword";
            lblPopPassword.Size = new Size(91, 25);
            lblPopPassword.TabIndex = 7;
            lblPopPassword.Text = "Password:";
            // 
            // txtPopUsername
            // 
            txtPopUsername.Location = new Point(138, 51);
            txtPopUsername.Name = "txtPopUsername";
            txtPopUsername.Size = new Size(360, 31);
            txtPopUsername.TabIndex = 6;
            // 
            // lblPopUsername
            // 
            lblPopUsername.AutoSize = true;
            lblPopUsername.Location = new Point(18, 54);
            lblPopUsername.Name = "lblPopUsername";
            lblPopUsername.Size = new Size(97, 25);
            lblPopUsername.TabIndex = 5;
            lblPopUsername.Text = "Username:";
            // 
            // chkPopSsl
            // 
            chkPopSsl.AutoSize = true;
            chkPopSsl.Checked = true;
            chkPopSsl.CheckState = CheckState.Checked;
            chkPopSsl.Location = new Point(694, 10);
            chkPopSsl.Name = "chkPopSsl";
            chkPopSsl.Size = new Size(116, 29);
            chkPopSsl.TabIndex = 4;
            chkPopSsl.Text = "Enable SSL";
            chkPopSsl.UseVisualStyleBackColor = true;
            // 
            // numPopPort
            // 
            numPopPort.Location = new Point(567, 9);
            numPopPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPopPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPopPort.Name = "numPopPort";
            numPopPort.Size = new Size(110, 31);
            numPopPort.TabIndex = 3;
            numPopPort.Value = new decimal(new int[] { 995, 0, 0, 0 });
            // 
            // lblPopPort
            // 
            lblPopPort.AutoSize = true;
            lblPopPort.Location = new Point(514, 12);
            lblPopPort.Name = "lblPopPort";
            lblPopPort.Size = new Size(47, 25);
            lblPopPort.TabIndex = 2;
            lblPopPort.Text = "Port:";
            // 
            // txtPopHost
            // 
            txtPopHost.Location = new Point(138, 9);
            txtPopHost.Name = "txtPopHost";
            txtPopHost.Size = new Size(360, 31);
            txtPopHost.TabIndex = 1;
            // 
            // lblPopHost
            // 
            lblPopHost.AutoSize = true;
            lblPopHost.Location = new Point(18, 12);
            lblPopHost.Name = "lblPopHost";
            lblPopHost.Size = new Size(105, 25);
            lblPopHost.TabIndex = 0;
            lblPopHost.Text = "POP3 Host:";
            // 
            // tabImap
            // 
            tabImap.Controls.Add(txtImapLog);
            tabImap.Controls.Add(btnImapClearLog);
            tabImap.Controls.Add(btnImapTest);
            tabImap.Controls.Add(txtImapPassword);
            tabImap.Controls.Add(lblImapPassword);
            tabImap.Controls.Add(txtImapUsername);
            tabImap.Controls.Add(lblImapUsername);
            tabImap.Controls.Add(chkImapSsl);
            tabImap.Controls.Add(numImapPort);
            tabImap.Controls.Add(lblImapPort);
            tabImap.Controls.Add(txtImapHost);
            tabImap.Controls.Add(lblImapHost);
            tabImap.Location = new Point(4, 34);
            tabImap.Name = "tabImap";
            tabImap.Padding = new Padding(3);
            tabImap.Size = new Size(956, 665);
            tabImap.TabIndex = 2;
            tabImap.Text = "IMAP";
            tabImap.UseVisualStyleBackColor = true;
            // 
            // txtImapLog
            // 
            txtImapLog.Location = new Point(18, 150);
            txtImapLog.Multiline = true;
            txtImapLog.Name = "txtImapLog";
            txtImapLog.ReadOnly = true;
            txtImapLog.ScrollBars = ScrollBars.Both;
            txtImapLog.Size = new Size(914, 496);
            txtImapLog.TabIndex = 11;
            txtImapLog.WordWrap = false;
            // 
            // btnImapClearLog
            // 
            btnImapClearLog.Location = new Point(326, 93);
            btnImapClearLog.Name = "btnImapClearLog";
            btnImapClearLog.Size = new Size(128, 40);
            btnImapClearLog.TabIndex = 10;
            btnImapClearLog.Text = "Clear Log";
            btnImapClearLog.UseVisualStyleBackColor = true;
            btnImapClearLog.Click += btnImapClearLog_Click;
            // 
            // btnImapTest
            // 
            btnImapTest.Location = new Point(138, 93);
            btnImapTest.Name = "btnImapTest";
            btnImapTest.Size = new Size(172, 40);
            btnImapTest.TabIndex = 9;
            btnImapTest.Text = "Test IMAP Login";
            btnImapTest.UseVisualStyleBackColor = true;
            btnImapTest.Click += btnImapTest_Click;
            // 
            // txtImapPassword
            // 
            txtImapPassword.Location = new Point(611, 51);
            txtImapPassword.Name = "txtImapPassword";
            txtImapPassword.Size = new Size(321, 31);
            txtImapPassword.TabIndex = 8;
            txtImapPassword.UseSystemPasswordChar = true;
            // 
            // lblImapPassword
            // 
            lblImapPassword.AutoSize = true;
            lblImapPassword.Location = new Point(514, 54);
            lblImapPassword.Name = "lblImapPassword";
            lblImapPassword.Size = new Size(91, 25);
            lblImapPassword.TabIndex = 7;
            lblImapPassword.Text = "Password:";
            // 
            // txtImapUsername
            // 
            txtImapUsername.Location = new Point(138, 51);
            txtImapUsername.Name = "txtImapUsername";
            txtImapUsername.Size = new Size(360, 31);
            txtImapUsername.TabIndex = 6;
            // 
            // lblImapUsername
            // 
            lblImapUsername.AutoSize = true;
            lblImapUsername.Location = new Point(18, 54);
            lblImapUsername.Name = "lblImapUsername";
            lblImapUsername.Size = new Size(97, 25);
            lblImapUsername.TabIndex = 5;
            lblImapUsername.Text = "Username:";
            // 
            // chkImapSsl
            // 
            chkImapSsl.AutoSize = true;
            chkImapSsl.Checked = true;
            chkImapSsl.CheckState = CheckState.Checked;
            chkImapSsl.Location = new Point(694, 10);
            chkImapSsl.Name = "chkImapSsl";
            chkImapSsl.Size = new Size(116, 29);
            chkImapSsl.TabIndex = 4;
            chkImapSsl.Text = "Enable SSL";
            chkImapSsl.UseVisualStyleBackColor = true;
            // 
            // numImapPort
            // 
            numImapPort.Location = new Point(567, 9);
            numImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numImapPort.Name = "numImapPort";
            numImapPort.Size = new Size(110, 31);
            numImapPort.TabIndex = 3;
            numImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
            // 
            // lblImapPort
            // 
            lblImapPort.AutoSize = true;
            lblImapPort.Location = new Point(514, 12);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(47, 25);
            lblImapPort.TabIndex = 2;
            lblImapPort.Text = "Port:";
            // 
            // txtImapHost
            // 
            txtImapHost.Location = new Point(138, 9);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(360, 31);
            txtImapHost.TabIndex = 1;
            // 
            // lblImapHost
            // 
            lblImapHost.AutoSize = true;
            lblImapHost.Location = new Point(18, 12);
            lblImapHost.Name = "lblImapHost";
            lblImapHost.Size = new Size(106, 25);
            lblImapHost.TabIndex = 0;
            lblImapHost.Text = "IMAP Host:";
            // 
            // frmTester
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 703);
            Controls.Add(tabMain);
            MinimumSize = new Size(980, 750);
            Name = "frmTester";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mail Protocol Tester (SMTP / POP3 / IMAP)";
            tabMain.ResumeLayout(false);
            tabSmtp.ResumeLayout(false);
            tabSmtp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            tabPop3.ResumeLayout(false);
            tabPop3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPopPort).EndInit();
            tabImap.ResumeLayout(false);
            tabImap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabSmtp;
        private TabPage tabPop3;
        private TabPage tabImap;
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private NumericUpDown numPort;
        private CheckBox chkEnableSsl;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private TextBox txtBody;
        private Button btnSmtpSend;
        private Button btnSmtpClearLog;
        private TextBox txtSmtpLog;
        private TextBox txtPopLog;
        private Button btnPopClearLog;
        private Button btnPopTest;
        private TextBox txtPopPassword;
        private Label lblPopPassword;
        private TextBox txtPopUsername;
        private Label lblPopUsername;
        private CheckBox chkPopSsl;
        private NumericUpDown numPopPort;
        private Label lblPopPort;
        private TextBox txtPopHost;
        private Label lblPopHost;
        private TextBox txtImapLog;
        private Button btnImapClearLog;
        private Button btnImapTest;
        private TextBox txtImapPassword;
        private Label lblImapPassword;
        private TextBox txtImapUsername;
        private Label lblImapUsername;
        private CheckBox chkImapSsl;
        private NumericUpDown numImapPort;
        private Label lblImapPort;
        private TextBox txtImapHost;
        private Label lblImapHost;
    }
}
