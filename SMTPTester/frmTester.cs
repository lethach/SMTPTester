using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SMTPTester
{
    public partial class frmTester : Form
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private readonly string settingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SMTPTester",
            "settings.json");

        private readonly List<ConnectionProfile> profiles = [];
        private bool suppressProfileSelectionChanged;

        public frmTester()
        {
            InitializeComponent();

            txtHost.Text = "smtp.gmail.com";
            txtSubject.Text = "SMTP test from SMTPTester";
            txtBody.Text = "This is a test email.";

            txtPopHost.Text = "pop.gmail.com";
            txtImapHost.Text = "imap.gmail.com";

            LoadSavedSettings();
            EnsureAtLeastOneProfile();
            BindProfiles();
            FormClosing += frmTester_FormClosing;
        }

        private async void btnSmtpSend_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateSmtpInput();

                btnSmtpSend.Enabled = false;
                AppendSmtpLog("Starting SMTP test...");

                using var message = new MailMessage(txtFrom.Text.Trim(), txtTo.Text.Trim())
                {
                    Subject = txtSubject.Text,
                    Body = txtBody.Text,
                    IsBodyHtml = false
                };

                using var smtpClient = new SmtpClient(txtHost.Text.Trim(), (int)numPort.Value)
                {
                    EnableSsl = chkEnableSsl.Checked,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(txtUsername.Text.Trim(), txtPassword.Text)
                };

                await smtpClient.SendMailAsync(message);
                AppendSmtpLog("Email sent successfully.");
            }
            catch (Exception ex)
            {
                AppendSmtpLog($"Send failed: {ex.Message}");
            }
            finally
            {
                btnSmtpSend.Enabled = true;
            }
        }

        private void btnSmtpClearLog_Click(object sender, EventArgs e)
        {
            txtSmtpLog.Clear();
        }

        private async void btnPopTest_Click(object sender, EventArgs e)
        {
            try
            {
                ValidatePopInput();
                btnPopTest.Enabled = false;
                AppendPopLog("Starting POP3 login test...");

                await Task.Run(() => TestPop3Login(
                    txtPopHost.Text.Trim(),
                    (int)numPopPort.Value,
                    chkPopSsl.Checked,
                    txtPopUsername.Text.Trim(),
                    txtPopPassword.Text));

                AppendPopLog("POP3 login successful.");
            }
            catch (Exception ex)
            {
                AppendPopLog($"POP3 test failed: {ex.Message}");
            }
            finally
            {
                btnPopTest.Enabled = true;
            }
        }

        private void btnPopClearLog_Click(object sender, EventArgs e)
        {
            txtPopLog.Clear();
        }

        private async void btnImapTest_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateImapInput();
                btnImapTest.Enabled = false;
                AppendImapLog("Starting IMAP login test...");

                await Task.Run(() => TestImapLogin(
                    txtImapHost.Text.Trim(),
                    (int)numImapPort.Value,
                    chkImapSsl.Checked,
                    txtImapUsername.Text.Trim(),
                    txtImapPassword.Text));

                AppendImapLog("IMAP login successful.");
            }
            catch (Exception ex)
            {
                AppendImapLog($"IMAP test failed: {ex.Message}");
            }
            finally
            {
                btnImapTest.Enabled = true;
            }
        }

        private void btnImapClearLog_Click(object sender, EventArgs e)
        {
            txtImapLog.Clear();
        }

        private void cboProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressProfileSelectionChanged || cboProfiles.SelectedItem is not ConnectionProfile profile)
            {
                return;
            }

            ApplyProfile(profile);
        }

        private void btnNewProfile_Click(object sender, EventArgs e)
        {
            var profileName = PromptForProfileName("New Profile", "Enter a profile name:");
            if (string.IsNullOrWhiteSpace(profileName))
            {
                return;
            }

            if (profiles.Any(p => string.Equals(p.Name, profileName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A profile with the same name already exists.", "SMTPTester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var profile = CaptureCurrentProfile(profileName);
            profiles.Add(profile);
            BindProfiles(profile.Name);
            AppendSmtpLog($"Profile '{profile.Name}' created.");
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            var profileName = cboProfiles.SelectedItem is ConnectionProfile selectedProfile
                ? selectedProfile.Name
                : PromptForProfileName("Save Profile", "Enter a profile name:");

            if (string.IsNullOrWhiteSpace(profileName))
            {
                return;
            }

            var profile = CaptureCurrentProfile(profileName);
            var existingIndex = profiles.FindIndex(p => string.Equals(p.Name, profileName, StringComparison.OrdinalIgnoreCase));
            if (existingIndex >= 0)
            {
                profiles[existingIndex] = profile;
            }
            else
            {
                profiles.Add(profile);
            }

            BindProfiles(profile.Name);
            SaveSettings();
            AppendSmtpLog($"Profile '{profile.Name}' saved.");
        }

        private void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            if (cboProfiles.SelectedItem is not ConnectionProfile profile)
            {
                return;
            }

            if (profiles.Count == 1)
            {
                MessageBox.Show("At least one profile is required.", "SMTPTester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Delete profile '{profile.Name}'?",
                "SMTPTester",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            profiles.Remove(profile);
            BindProfiles(profiles[0].Name);
            SaveSettings();
            AppendSmtpLog($"Profile '{profile.Name}' deleted.");
        }

        private void btnDuplicateProfile_Click(object sender, EventArgs e)
        {
            if (cboProfiles.SelectedItem is not ConnectionProfile profile)
            {
                return;
            }

            var profileName = PromptForProfileName("Duplicate Profile", "Enter a new profile name:");
            if (string.IsNullOrWhiteSpace(profileName))
            {
                return;
            }

            if (profiles.Any(p => string.Equals(p.Name, profileName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A profile with the same name already exists.", "SMTPTester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var duplicate = new ConnectionProfile
            {
                Name = profileName,
                RememberPasswords = profile.RememberPasswords,
                Smtp = new SmtpSettings
                {
                    Host = profile.Smtp.Host,
                    Port = profile.Smtp.Port,
                    EnableSsl = profile.Smtp.EnableSsl,
                    Username = profile.Smtp.Username,
                    EncryptedPassword = profile.Smtp.EncryptedPassword,
                    From = profile.Smtp.From,
                    To = profile.Smtp.To,
                    Subject = profile.Smtp.Subject,
                    Body = profile.Smtp.Body
                },
                Pop3 = new ProtocolSettings
                {
                    Host = profile.Pop3.Host,
                    Port = profile.Pop3.Port,
                    EnableSsl = profile.Pop3.EnableSsl,
                    Username = profile.Pop3.Username,
                    EncryptedPassword = profile.Pop3.EncryptedPassword
                },
                Imap = new ProtocolSettings
                {
                    Host = profile.Imap.Host,
                    Port = profile.Imap.Port,
                    EnableSsl = profile.Imap.EnableSsl,
                    Username = profile.Imap.Username,
                    EncryptedPassword = profile.Imap.EncryptedPassword
                }
            };

            profiles.Add(duplicate);
            BindProfiles(duplicate.Name);
            SaveSettings();
            AppendSmtpLog($"Profile '{profile.Name}' duplicated to '{duplicate.Name}'.");
        }

        private void btnExportProfile_Click(object sender, EventArgs e)
        {
            if (cboProfiles.SelectedItem is not ConnectionProfile profile)
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = $"{profile.Name}.json",
                Title = "Export Profile"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var json = JsonSerializer.Serialize(profile, JsonOptions);
                File.WriteAllText(dialog.FileName, json);
                AppendSmtpLog($"Profile '{profile.Name}' exported to '{dialog.FileName}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to export profile.{Environment.NewLine}{ex.Message}", "SMTPTester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnImportProfile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Import Profile"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var json = File.ReadAllText(dialog.FileName);
                var imported = JsonSerializer.Deserialize<ConnectionProfile>(json, JsonOptions);
                if (imported is null || string.IsNullOrWhiteSpace(imported.Name))
                {
                    throw new InvalidOperationException("Invalid profile file.");
                }

                var profile = imported;
                if (profiles.Any(p => string.Equals(p.Name, profile.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    var profileName = PromptForProfileName("Import Profile", "Profile name already exists. Enter a new name:");
                    if (string.IsNullOrWhiteSpace(profileName))
                    {
                        return;
                    }

                    profile = new ConnectionProfile
                    {
                        Name = profileName,
                        RememberPasswords = imported.RememberPasswords,
                        Smtp = imported.Smtp,
                        Pop3 = imported.Pop3,
                        Imap = imported.Imap
                    };
                }

                profiles.Add(profile);
                BindProfiles(profile.Name);
                SaveSettings();
                AppendSmtpLog($"Profile '{profile.Name}' imported from '{dialog.FileName}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to import profile.{Environment.NewLine}{ex.Message}", "SMTPTester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmTester_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }

        private void LoadSavedSettings()
        {
            try
            {
                if (!File.Exists(settingsFilePath))
                {
                    return;
                }

                var json = File.ReadAllText(settingsFilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (settings is null)
                {
                    return;
                }

                profiles.Clear();

                if (settings.Profiles.Count > 0)
                {
                    profiles.AddRange(settings.Profiles);
                }
                else if (settings.Smtp is not null && settings.Pop3 is not null && settings.Imap is not null)
                {
                    profiles.Add(new ConnectionProfile
                    {
                        Name = settings.SelectedProfileName,
                        Smtp = settings.Smtp,
                        Pop3 = settings.Pop3,
                        Imap = settings.Imap
                    });
                }

                if (profiles.Count > 0)
                {
                    var selectedName = string.IsNullOrWhiteSpace(settings.SelectedProfileName)
                        ? profiles[0].Name
                        : settings.SelectedProfileName;
                    BindProfiles(selectedName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load saved settings.{Environment.NewLine}{ex.Message}",
                    "SMTPTester",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SaveSettings()
        {
            try
            {
                SaveSelectedProfileIfPossible();

                var settings = new AppSettings
                {
                    SelectedProfileName = GetSelectedProfileName(),
                    Profiles = [.. profiles]
                };

                var directory = Path.GetDirectoryName(settingsFilePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(settingsFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to save settings.{Environment.NewLine}{ex.Message}",
                    "SMTPTester",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SaveSelectedProfileIfPossible()
        {
            if (cboProfiles.SelectedItem is not ConnectionProfile selectedProfile)
            {
                return;
            }

            var index = profiles.FindIndex(p => string.Equals(p.Name, selectedProfile.Name, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                profiles[index] = CaptureCurrentProfile(selectedProfile.Name);
            }
        }

        private void EnsureAtLeastOneProfile()
        {
            if (profiles.Count > 0)
            {
                return;
            }

            profiles.Add(CaptureCurrentProfile("Default"));
        }

        private void BindProfiles(string? profileName = null)
        {
            suppressProfileSelectionChanged = true;
            cboProfiles.DataSource = null;
            cboProfiles.DisplayMember = nameof(ConnectionProfile.Name);
            cboProfiles.DataSource = profiles;

            var selected = profiles.FirstOrDefault(p => string.Equals(p.Name, profileName, StringComparison.OrdinalIgnoreCase))
                ?? profiles.FirstOrDefault();

            cboProfiles.SelectedItem = selected;
            suppressProfileSelectionChanged = false;

            if (selected is not null)
            {
                ApplyProfile(selected);
            }
        }

        private ConnectionProfile CaptureCurrentProfile(string profileName)
        {
            var rememberPasswords = chkRememberPasswords.Checked;

            return new ConnectionProfile
            {
                Name = profileName,
                RememberPasswords = rememberPasswords,
                Smtp = new SmtpSettings
                {
                    Host = txtHost.Text.Trim(),
                    Port = (int)numPort.Value,
                    EnableSsl = chkEnableSsl.Checked,
                    Username = txtUsername.Text.Trim(),
                    EncryptedPassword = rememberPasswords ? Encrypt(txtPassword.Text) : string.Empty,
                    From = txtFrom.Text.Trim(),
                    To = txtTo.Text.Trim(),
                    Subject = txtSubject.Text,
                    Body = txtBody.Text
                },
                Pop3 = new ProtocolSettings
                {
                    Host = txtPopHost.Text.Trim(),
                    Port = (int)numPopPort.Value,
                    EnableSsl = chkPopSsl.Checked,
                    Username = txtPopUsername.Text.Trim(),
                    EncryptedPassword = rememberPasswords ? Encrypt(txtPopPassword.Text) : string.Empty
                },
                Imap = new ProtocolSettings
                {
                    Host = txtImapHost.Text.Trim(),
                    Port = (int)numImapPort.Value,
                    EnableSsl = chkImapSsl.Checked,
                    Username = txtImapUsername.Text.Trim(),
                    EncryptedPassword = rememberPasswords ? Encrypt(txtImapPassword.Text) : string.Empty
                }
            };
        }

        private void ApplyProfile(ConnectionProfile profile)
        {
            txtHost.Text = profile.Smtp.Host;
            numPort.Value = NormalizePort(profile.Smtp.Port, numPort);
            chkEnableSsl.Checked = profile.Smtp.EnableSsl;
            txtUsername.Text = profile.Smtp.Username;
            txtPassword.Text = Decrypt(profile.Smtp.EncryptedPassword);
            txtFrom.Text = profile.Smtp.From;
            txtTo.Text = profile.Smtp.To;
            txtSubject.Text = profile.Smtp.Subject;
            txtBody.Text = profile.Smtp.Body;

            txtPopHost.Text = profile.Pop3.Host;
            numPopPort.Value = NormalizePort(profile.Pop3.Port, numPopPort);
            chkPopSsl.Checked = profile.Pop3.EnableSsl;
            txtPopUsername.Text = profile.Pop3.Username;
            txtPopPassword.Text = Decrypt(profile.Pop3.EncryptedPassword);

            txtImapHost.Text = profile.Imap.Host;
            numImapPort.Value = NormalizePort(profile.Imap.Port, numImapPort);
            chkImapSsl.Checked = profile.Imap.EnableSsl;
            txtImapUsername.Text = profile.Imap.Username;
            txtImapPassword.Text = Decrypt(profile.Imap.EncryptedPassword);

            chkRememberPasswords.Checked = profile.RememberPasswords;
        }

        private static string GetSelectedProfileName(ComboBox? comboBox = null)
        {
            return comboBox?.SelectedItem is ConnectionProfile profile ? profile.Name : "Default";
        }

        private string GetSelectedProfileName()
        {
            return GetSelectedProfileName(cboProfiles);
        }

        private static string Encrypt(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var data = Encoding.UTF8.GetBytes(value);
            var encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encrypted);
        }

        private static string Decrypt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            try
            {
                var data = Convert.FromBase64String(value);
                var decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decrypted);
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string? PromptForProfileName(string title, string label)
        {
            using var dialog = new Form
            {
                Width = 420,
                Height = 170,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false
            };

            var lbl = new Label { Left = 15, Top = 20, Text = label, AutoSize = true };
            var txt = new TextBox { Left = 15, Top = 50, Width = 370 };
            var ok = new Button { Text = "OK", Left = 229, Width = 75, Top = 88, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 310, Width = 75, Top = 88, DialogResult = DialogResult.Cancel };

            dialog.Controls.Add(lbl);
            dialog.Controls.Add(txt);
            dialog.Controls.Add(ok);
            dialog.Controls.Add(cancel);
            dialog.AcceptButton = ok;
            dialog.CancelButton = cancel;

            return dialog.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
        }

        private static decimal NormalizePort(int port, NumericUpDown control)
        {
            var minimum = decimal.ToInt32(control.Minimum);
            var maximum = decimal.ToInt32(control.Maximum);
            var normalized = Math.Clamp(port, minimum, maximum);
            return normalized;
        }

        private static void TestPop3Login(string host, int port, bool ssl, string username, string password)
        {
            using var client = new TcpClient();
            client.Connect(host, port);

            using var stream = client.GetStream();
            Stream transport = stream;

            if (ssl)
            {
                var sslStream = new SslStream(stream, false, (_, _, _, _) => true);
                sslStream.AuthenticateAsClient(host);
                transport = sslStream;
            }

            using var reader = new StreamReader(transport, Encoding.ASCII, leaveOpen: true);
            using var writer = new StreamWriter(transport, Encoding.ASCII, leaveOpen: true) { NewLine = "\r\n", AutoFlush = true };

            var greeting = reader.ReadLine() ?? string.Empty;
            EnsurePopOk(greeting, "POP3 greeting");

            writer.WriteLine($"USER {username}");
            EnsurePopOk(reader.ReadLine() ?? string.Empty, "POP3 USER");

            writer.WriteLine($"PASS {password}");
            EnsurePopOk(reader.ReadLine() ?? string.Empty, "POP3 PASS");

            writer.WriteLine("QUIT");
            _ = reader.ReadLine();
        }

        private static void TestImapLogin(string host, int port, bool ssl, string username, string password)
        {
            using var client = new TcpClient();
            client.Connect(host, port);

            using var stream = client.GetStream();
            Stream transport = stream;

            if (ssl)
            {
                var sslStream = new SslStream(stream, false, (_, _, _, _) => true);
                sslStream.AuthenticateAsClient(host);
                transport = sslStream;
            }

            using var reader = new StreamReader(transport, Encoding.ASCII, leaveOpen: true);
            using var writer = new StreamWriter(transport, Encoding.ASCII, leaveOpen: true) { NewLine = "\r\n", AutoFlush = true };

            _ = reader.ReadLine();

            writer.WriteLine($"a001 LOGIN {EscapeImapString(username)} {EscapeImapString(password)}");
            var loginResponse = ReadImapTaggedResponse(reader, "a001");
            if (!loginResponse.Contains("OK", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"IMAP LOGIN failed: {loginResponse}");
            }

            writer.WriteLine("a002 LOGOUT");
            _ = ReadImapTaggedResponse(reader, "a002");
        }

        private static void EnsurePopOk(string response, string step)
        {
            if (!response.StartsWith("+OK", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"{step} failed: {response}");
            }
        }

        private static string ReadImapTaggedResponse(StreamReader reader, string tag)
        {
            string? line;
            string latest = string.Empty;

            while ((line = reader.ReadLine()) is not null)
            {
                latest = line;
                if (line.StartsWith(tag + " ", StringComparison.OrdinalIgnoreCase))
                {
                    return line;
                }
            }

            throw new InvalidOperationException($"IMAP server closed connection unexpectedly. Last response: {latest}");
        }

        private static string EscapeImapString(string value)
        {
            var escaped = value.Replace("\\", "\\\\").Replace("\"", "\\\"");
            return $"\"{escaped}\"";
        }

        private void ValidateSmtpInput()
        {
            if (string.IsNullOrWhiteSpace(txtHost.Text))
            {
                throw new InvalidOperationException("SMTP host is required.");
            }

            if (string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                throw new InvalidOperationException("From email is required.");
            }

            if (string.IsNullOrWhiteSpace(txtTo.Text))
            {
                throw new InvalidOperationException("To email is required.");
            }

            _ = new MailAddress(txtFrom.Text.Trim());
            _ = new MailAddress(txtTo.Text.Trim());
        }

        private void ValidatePopInput()
        {
            if (string.IsNullOrWhiteSpace(txtPopHost.Text))
            {
                throw new InvalidOperationException("POP3 host is required.");
            }

            if (string.IsNullOrWhiteSpace(txtPopUsername.Text) || string.IsNullOrWhiteSpace(txtPopPassword.Text))
            {
                throw new InvalidOperationException("POP3 username/password is required.");
            }
        }

        private void ValidateImapInput()
        {
            if (string.IsNullOrWhiteSpace(txtImapHost.Text))
            {
                throw new InvalidOperationException("IMAP host is required.");
            }

            if (string.IsNullOrWhiteSpace(txtImapUsername.Text) || string.IsNullOrWhiteSpace(txtImapPassword.Text))
            {
                throw new InvalidOperationException("IMAP username/password is required.");
            }
        }

        private void AppendSmtpLog(string message)
        {
            txtSmtpLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void AppendPopLog(string message)
        {
            txtPopLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void AppendImapLog(string message)
        {
            txtImapLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}
