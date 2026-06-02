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
            chkRememberPasswords = new CheckBox();
            btnImportProfile = new Button();
            btnExportProfile = new Button();
            btnDuplicateProfile = new Button();
            btnDeleteProfile = new Button();
            btnSaveProfile = new Button();
            btnNewProfile = new Button();
            cboProfiles = new ComboBox();
            lblProfile = new Label();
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
            tabMain.Margin = new Padding(2, 2, 2, 2);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(675, 427);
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
            tabSmtp.Controls.Add(chkRememberPasswords);
            tabSmtp.Controls.Add(btnImportProfile);
            tabSmtp.Controls.Add(btnExportProfile);
            tabSmtp.Controls.Add(btnDuplicateProfile);
            tabSmtp.Controls.Add(btnDeleteProfile);
            tabSmtp.Controls.Add(btnSaveProfile);
            tabSmtp.Controls.Add(btnNewProfile);
            tabSmtp.Controls.Add(cboProfiles);
            tabSmtp.Controls.Add(lblProfile);
            tabSmtp.Location = new Point(4, 24);
            tabSmtp.Margin = new Padding(2, 2, 2, 2);
            tabSmtp.Name = "tabSmtp";
            tabSmtp.Padding = new Padding(2, 2, 2, 2);
            tabSmtp.Size = new Size(667, 399);
            tabSmtp.TabIndex = 0;
            tabSmtp.Text = "SMTP";
            tabSmtp.UseVisualStyleBackColor = true;
            // 
            // txtSmtpLog
            // 
            txtSmtpLog.Location = new Point(13, 278);
            txtSmtpLog.Margin = new Padding(2, 2, 2, 2);
            txtSmtpLog.Multiline = true;
            txtSmtpLog.Name = "txtSmtpLog";
            txtSmtpLog.ReadOnly = true;
            txtSmtpLog.ScrollBars = ScrollBars.Both;
            txtSmtpLog.Size = new Size(641, 111);
            txtSmtpLog.TabIndex = 25;
            txtSmtpLog.WordWrap = false;
            // 
            // btnSmtpClearLog
            // 
            btnSmtpClearLog.Location = new Point(223, 246);
            btnSmtpClearLog.Margin = new Padding(2, 2, 2, 2);
            btnSmtpClearLog.Name = "btnSmtpClearLog";
            btnSmtpClearLog.Size = new Size(90, 28);
            btnSmtpClearLog.TabIndex = 24;
            btnSmtpClearLog.Text = "Clear Log";
            btnSmtpClearLog.UseVisualStyleBackColor = true;
            btnSmtpClearLog.Click += btnSmtpClearLog_Click;
            // 
            // btnSmtpSend
            // 
            btnSmtpSend.Location = new Point(97, 246);
            btnSmtpSend.Margin = new Padding(2, 2, 2, 2);
            btnSmtpSend.Name = "btnSmtpSend";
            btnSmtpSend.Size = new Size(113, 28);
            btnSmtpSend.TabIndex = 23;
            btnSmtpSend.Text = "Send Test Email";
            btnSmtpSend.UseVisualStyleBackColor = true;
            btnSmtpSend.Click += btnSmtpSend_Click;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(97, 137);
            txtBody.Margin = new Padding(2, 2, 2, 2);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(557, 101);
            txtBody.TabIndex = 22;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(13, 139);
            lblBody.Margin = new Padding(2, 0, 2, 0);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(37, 15);
            lblBody.TabIndex = 15;
            lblBody.Text = "Body:";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(97, 111);
            txtSubject.Margin = new Padding(2, 2, 2, 2);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(557, 23);
            txtSubject.TabIndex = 21;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(13, 113);
            lblSubject.Margin = new Padding(2, 0, 2, 0);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(49, 15);
            lblSubject.TabIndex = 13;
            lblSubject.Text = "Subject:";
            // 
            // txtTo
            // 
            txtTo.Location = new Point(97, 86);
            txtTo.Margin = new Padding(2, 2, 2, 2);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(557, 23);
            txtTo.TabIndex = 20;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(13, 88);
            lblTo.Margin = new Padding(2, 0, 2, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(23, 15);
            lblTo.TabIndex = 11;
            lblTo.Text = "To:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(97, 61);
            txtFrom.Margin = new Padding(2, 2, 2, 2);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(557, 23);
            txtFrom.TabIndex = 19;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(13, 62);
            lblFrom.Margin = new Padding(2, 0, 2, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(38, 15);
            lblFrom.TabIndex = 9;
            lblFrom.Text = "From:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(428, 61);
            txtPassword.Margin = new Padding(2, 2, 2, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(226, 23);
            txtPassword.TabIndex = 18;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(360, 62);
            lblPassword.Margin = new Padding(2, 0, 2, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 17;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(97, 61);
            txtUsername.Margin = new Padding(2, 2, 2, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(253, 23);
            txtUsername.TabIndex = 16;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(13, 62);
            lblUsername.Margin = new Padding(2, 0, 2, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 15;
            lblUsername.Text = "Username:";
            // 
            // chkEnableSsl
            // 
            chkEnableSsl.AutoSize = true;
            chkEnableSsl.Checked = true;
            chkEnableSsl.CheckState = CheckState.Checked;
            chkEnableSsl.Location = new Point(486, 86);
            chkEnableSsl.Margin = new Padding(2, 2, 2, 2);
            chkEnableSsl.Name = "chkEnableSsl";
            chkEnableSsl.Size = new Size(82, 19);
            chkEnableSsl.TabIndex = 8;
            chkEnableSsl.Text = "Enable SSL";
            chkEnableSsl.UseVisualStyleBackColor = true;
            // 
            // numPort
            // 
            numPort.Location = new Point(397, 86);
            numPort.Margin = new Padding(2, 2, 2, 2);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(77, 23);
            numPort.TabIndex = 7;
            numPort.Value = new decimal(new int[] { 587, 0, 0, 0 });
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(360, 88);
            lblPort.Margin = new Padding(2, 0, 2, 0);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 6;
            lblPort.Text = "Port:";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(97, 86);
            txtHost.Margin = new Padding(2, 2, 2, 2);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(253, 23);
            txtHost.TabIndex = 5;
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(13, 88);
            lblHost.Margin = new Padding(2, 0, 2, 0);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(69, 15);
            lblHost.TabIndex = 4;
            lblHost.Text = "SMTP Host:";
            // 
            // chkRememberPasswords
            // 
            chkRememberPasswords.AutoSize = true;
            chkRememberPasswords.Location = new Point(423, 35);
            chkRememberPasswords.Margin = new Padding(2, 2, 2, 2);
            chkRememberPasswords.Name = "chkRememberPasswords";
            chkRememberPasswords.Size = new Size(142, 19);
            chkRememberPasswords.TabIndex = 5;
            chkRememberPasswords.Text = "Remember passwords";
            chkRememberPasswords.UseVisualStyleBackColor = true;
            // 
            // btnImportProfile
            // 
            btnImportProfile.Location = new Point(591, 8);
            btnImportProfile.Margin = new Padding(2, 2, 2, 2);
            btnImportProfile.Name = "btnImportProfile";
            btnImportProfile.Size = new Size(62, 25);
            btnImportProfile.TabIndex = 7;
            btnImportProfile.Text = "Import";
            btnImportProfile.UseVisualStyleBackColor = true;
            btnImportProfile.Click += btnImportProfile_Click;
            // 
            // btnExportProfile
            // 
            btnExportProfile.Location = new Point(525, 8);
            btnExportProfile.Margin = new Padding(2, 2, 2, 2);
            btnExportProfile.Name = "btnExportProfile";
            btnExportProfile.Size = new Size(62, 25);
            btnExportProfile.TabIndex = 6;
            btnExportProfile.Text = "Export";
            btnExportProfile.UseVisualStyleBackColor = true;
            btnExportProfile.Click += btnExportProfile_Click;
            // 
            // btnDuplicateProfile
            // 
            btnDuplicateProfile.Location = new Point(423, 8);
            btnDuplicateProfile.Margin = new Padding(2, 2, 2, 2);
            btnDuplicateProfile.Name = "btnDuplicateProfile";
            btnDuplicateProfile.Size = new Size(98, 25);
            btnDuplicateProfile.TabIndex = 4;
            btnDuplicateProfile.Text = "Duplicate";
            btnDuplicateProfile.UseVisualStyleBackColor = true;
            btnDuplicateProfile.Click += btnDuplicateProfile_Click;
            // 
            // btnDeleteProfile
            // 
            btnDeleteProfile.Location = new Point(339, 33);
            btnDeleteProfile.Margin = new Padding(2, 2, 2, 2);
            btnDeleteProfile.Name = "btnDeleteProfile";
            btnDeleteProfile.Size = new Size(80, 24);
            btnDeleteProfile.TabIndex = 3;
            btnDeleteProfile.Text = "Delete";
            btnDeleteProfile.UseVisualStyleBackColor = true;
            btnDeleteProfile.Click += btnDeleteProfile_Click;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.Location = new Point(255, 33);
            btnSaveProfile.Margin = new Padding(2, 2, 2, 2);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(80, 24);
            btnSaveProfile.TabIndex = 2;
            btnSaveProfile.Text = "Save";
            btnSaveProfile.UseVisualStyleBackColor = true;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // btnNewProfile
            // 
            btnNewProfile.Location = new Point(171, 33);
            btnNewProfile.Margin = new Padding(2, 2, 2, 2);
            btnNewProfile.Name = "btnNewProfile";
            btnNewProfile.Size = new Size(80, 24);
            btnNewProfile.TabIndex = 1;
            btnNewProfile.Text = "New";
            btnNewProfile.UseVisualStyleBackColor = true;
            btnNewProfile.Click += btnNewProfile_Click;
            // 
            // cboProfiles
            // 
            cboProfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProfiles.FormattingEnabled = true;
            cboProfiles.Location = new Point(97, 10);
            cboProfiles.Margin = new Padding(2, 2, 2, 2);
            cboProfiles.Name = "cboProfiles";
            cboProfiles.Size = new Size(320, 23);
            cboProfiles.TabIndex = 0;
            cboProfiles.SelectedIndexChanged += cboProfiles_SelectedIndexChanged;
            // 
            // lblProfile
            // 
            lblProfile.AutoSize = true;
            lblProfile.Location = new Point(13, 12);
            lblProfile.Margin = new Padding(2, 0, 2, 0);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(44, 15);
            lblProfile.TabIndex = 0;
            lblProfile.Text = "Profile:";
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
            tabPop3.Location = new Point(4, 24);
            tabPop3.Margin = new Padding(2, 2, 2, 2);
            tabPop3.Name = "tabPop3";
            tabPop3.Padding = new Padding(2, 2, 2, 2);
            tabPop3.Size = new Size(667, 399);
            tabPop3.TabIndex = 1;
            tabPop3.Text = "POP3";
            tabPop3.UseVisualStyleBackColor = true;
            // 
            // txtPopLog
            // 
            txtPopLog.Location = new Point(13, 90);
            txtPopLog.Margin = new Padding(2, 2, 2, 2);
            txtPopLog.Multiline = true;
            txtPopLog.Name = "txtPopLog";
            txtPopLog.ReadOnly = true;
            txtPopLog.ScrollBars = ScrollBars.Both;
            txtPopLog.Size = new Size(641, 299);
            txtPopLog.TabIndex = 11;
            txtPopLog.WordWrap = false;
            // 
            // btnPopClearLog
            // 
            btnPopClearLog.Location = new Point(228, 56);
            btnPopClearLog.Margin = new Padding(2, 2, 2, 2);
            btnPopClearLog.Name = "btnPopClearLog";
            btnPopClearLog.Size = new Size(90, 28);
            btnPopClearLog.TabIndex = 10;
            btnPopClearLog.Text = "Clear Log";
            btnPopClearLog.UseVisualStyleBackColor = true;
            btnPopClearLog.Click += btnPopClearLog_Click;
            // 
            // btnPopTest
            // 
            btnPopTest.Location = new Point(97, 56);
            btnPopTest.Margin = new Padding(2, 2, 2, 2);
            btnPopTest.Name = "btnPopTest";
            btnPopTest.Size = new Size(120, 28);
            btnPopTest.TabIndex = 9;
            btnPopTest.Text = "Test POP3 Login";
            btnPopTest.UseVisualStyleBackColor = true;
            btnPopTest.Click += btnPopTest_Click;
            // 
            // txtPopPassword
            // 
            txtPopPassword.Location = new Point(428, 31);
            txtPopPassword.Margin = new Padding(2, 2, 2, 2);
            txtPopPassword.Name = "txtPopPassword";
            txtPopPassword.Size = new Size(226, 23);
            txtPopPassword.TabIndex = 8;
            txtPopPassword.UseSystemPasswordChar = true;
            // 
            // lblPopPassword
            // 
            lblPopPassword.AutoSize = true;
            lblPopPassword.Location = new Point(360, 32);
            lblPopPassword.Margin = new Padding(2, 0, 2, 0);
            lblPopPassword.Name = "lblPopPassword";
            lblPopPassword.Size = new Size(60, 15);
            lblPopPassword.TabIndex = 7;
            lblPopPassword.Text = "Password:";
            // 
            // txtPopUsername
            // 
            txtPopUsername.Location = new Point(97, 31);
            txtPopUsername.Margin = new Padding(2, 2, 2, 2);
            txtPopUsername.Name = "txtPopUsername";
            txtPopUsername.Size = new Size(253, 23);
            txtPopUsername.TabIndex = 6;
            // 
            // lblPopUsername
            // 
            lblPopUsername.AutoSize = true;
            lblPopUsername.Location = new Point(13, 32);
            lblPopUsername.Margin = new Padding(2, 0, 2, 0);
            lblPopUsername.Name = "lblPopUsername";
            lblPopUsername.Size = new Size(63, 15);
            lblPopUsername.TabIndex = 5;
            lblPopUsername.Text = "Username:";
            // 
            // chkPopSsl
            // 
            chkPopSsl.AutoSize = true;
            chkPopSsl.Checked = true;
            chkPopSsl.CheckState = CheckState.Checked;
            chkPopSsl.Location = new Point(486, 6);
            chkPopSsl.Margin = new Padding(2, 2, 2, 2);
            chkPopSsl.Name = "chkPopSsl";
            chkPopSsl.Size = new Size(82, 19);
            chkPopSsl.TabIndex = 4;
            chkPopSsl.Text = "Enable SSL";
            chkPopSsl.UseVisualStyleBackColor = true;
            // 
            // numPopPort
            // 
            numPopPort.Location = new Point(397, 5);
            numPopPort.Margin = new Padding(2, 2, 2, 2);
            numPopPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPopPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPopPort.Name = "numPopPort";
            numPopPort.Size = new Size(77, 23);
            numPopPort.TabIndex = 3;
            numPopPort.Value = new decimal(new int[] { 995, 0, 0, 0 });
            // 
            // lblPopPort
            // 
            lblPopPort.AutoSize = true;
            lblPopPort.Location = new Point(360, 7);
            lblPopPort.Margin = new Padding(2, 0, 2, 0);
            lblPopPort.Name = "lblPopPort";
            lblPopPort.Size = new Size(32, 15);
            lblPopPort.TabIndex = 2;
            lblPopPort.Text = "Port:";
            // 
            // txtPopHost
            // 
            txtPopHost.Location = new Point(97, 5);
            txtPopHost.Margin = new Padding(2, 2, 2, 2);
            txtPopHost.Name = "txtPopHost";
            txtPopHost.Size = new Size(253, 23);
            txtPopHost.TabIndex = 1;
            // 
            // lblPopHost
            // 
            lblPopHost.AutoSize = true;
            lblPopHost.Location = new Point(13, 7);
            lblPopHost.Margin = new Padding(2, 0, 2, 0);
            lblPopHost.Name = "lblPopHost";
            lblPopHost.Size = new Size(67, 15);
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
            tabImap.Location = new Point(4, 24);
            tabImap.Margin = new Padding(2, 2, 2, 2);
            tabImap.Name = "tabImap";
            tabImap.Padding = new Padding(2, 2, 2, 2);
            tabImap.Size = new Size(667, 399);
            tabImap.TabIndex = 2;
            tabImap.Text = "IMAP";
            tabImap.UseVisualStyleBackColor = true;
            // 
            // txtImapLog
            // 
            txtImapLog.Location = new Point(13, 90);
            txtImapLog.Margin = new Padding(2, 2, 2, 2);
            txtImapLog.Multiline = true;
            txtImapLog.Name = "txtImapLog";
            txtImapLog.ReadOnly = true;
            txtImapLog.ScrollBars = ScrollBars.Both;
            txtImapLog.Size = new Size(641, 299);
            txtImapLog.TabIndex = 11;
            txtImapLog.WordWrap = false;
            // 
            // btnImapClearLog
            // 
            btnImapClearLog.Location = new Point(228, 56);
            btnImapClearLog.Margin = new Padding(2, 2, 2, 2);
            btnImapClearLog.Name = "btnImapClearLog";
            btnImapClearLog.Size = new Size(90, 28);
            btnImapClearLog.TabIndex = 10;
            btnImapClearLog.Text = "Clear Log";
            btnImapClearLog.UseVisualStyleBackColor = true;
            btnImapClearLog.Click += btnImapClearLog_Click;
            // 
            // btnImapTest
            // 
            btnImapTest.Location = new Point(97, 56);
            btnImapTest.Margin = new Padding(2, 2, 2, 2);
            btnImapTest.Name = "btnImapTest";
            btnImapTest.Size = new Size(120, 28);
            btnImapTest.TabIndex = 9;
            btnImapTest.Text = "Test IMAP Login";
            btnImapTest.UseVisualStyleBackColor = true;
            btnImapTest.Click += btnImapTest_Click;
            // 
            // txtImapPassword
            // 
            txtImapPassword.Location = new Point(428, 31);
            txtImapPassword.Margin = new Padding(2, 2, 2, 2);
            txtImapPassword.Name = "txtImapPassword";
            txtImapPassword.Size = new Size(226, 23);
            txtImapPassword.TabIndex = 8;
            txtImapPassword.UseSystemPasswordChar = true;
            // 
            // lblImapPassword
            // 
            lblImapPassword.AutoSize = true;
            lblImapPassword.Location = new Point(360, 32);
            lblImapPassword.Margin = new Padding(2, 0, 2, 0);
            lblImapPassword.Name = "lblImapPassword";
            lblImapPassword.Size = new Size(60, 15);
            lblImapPassword.TabIndex = 7;
            lblImapPassword.Text = "Password:";
            // 
            // txtImapUsername
            // 
            txtImapUsername.Location = new Point(97, 31);
            txtImapUsername.Margin = new Padding(2, 2, 2, 2);
            txtImapUsername.Name = "txtImapUsername";
            txtImapUsername.Size = new Size(253, 23);
            txtImapUsername.TabIndex = 6;
            // 
            // lblImapUsername
            // 
            lblImapUsername.AutoSize = true;
            lblImapUsername.Location = new Point(13, 32);
            lblImapUsername.Margin = new Padding(2, 0, 2, 0);
            lblImapUsername.Name = "lblImapUsername";
            lblImapUsername.Size = new Size(63, 15);
            lblImapUsername.TabIndex = 5;
            lblImapUsername.Text = "Username:";
            // 
            // chkImapSsl
            // 
            chkImapSsl.AutoSize = true;
            chkImapSsl.Checked = true;
            chkImapSsl.CheckState = CheckState.Checked;
            chkImapSsl.Location = new Point(486, 6);
            chkImapSsl.Margin = new Padding(2, 2, 2, 2);
            chkImapSsl.Name = "chkImapSsl";
            chkImapSsl.Size = new Size(82, 19);
            chkImapSsl.TabIndex = 4;
            chkImapSsl.Text = "Enable SSL";
            chkImapSsl.UseVisualStyleBackColor = true;
            // 
            // numImapPort
            // 
            numImapPort.Location = new Point(397, 5);
            numImapPort.Margin = new Padding(2, 2, 2, 2);
            numImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numImapPort.Name = "numImapPort";
            numImapPort.Size = new Size(77, 23);
            numImapPort.TabIndex = 3;
            numImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
            // 
            // lblImapPort
            // 
            lblImapPort.AutoSize = true;
            lblImapPort.Location = new Point(360, 7);
            lblImapPort.Margin = new Padding(2, 0, 2, 0);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(32, 15);
            lblImapPort.TabIndex = 2;
            lblImapPort.Text = "Port:";
            // 
            // txtImapHost
            // 
            txtImapHost.Location = new Point(97, 5);
            txtImapHost.Margin = new Padding(2, 2, 2, 2);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(253, 23);
            txtImapHost.TabIndex = 1;
            // 
            // lblImapHost
            // 
            lblImapHost.AutoSize = true;
            lblImapHost.Location = new Point(13, 7);
            lblImapHost.Margin = new Padding(2, 0, 2, 0);
            lblImapHost.Name = "lblImapHost";
            lblImapHost.Size = new Size(67, 15);
            lblImapHost.TabIndex = 0;
            lblImapHost.Text = "IMAP Host:";
            // 
            // frmTester
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 427);
            Controls.Add(tabMain);
            Margin = new Padding(2, 2, 2, 2);
            MinimumSize = new Size(691, 466);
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
        private CheckBox chkRememberPasswords;
        private Button btnImportProfile;
        private Button btnExportProfile;
        private Button btnDuplicateProfile;
        private Button btnDeleteProfile;
        private Button btnSaveProfile;
        private Button btnNewProfile;
        private ComboBox cboProfiles;
        private Label lblProfile;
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
