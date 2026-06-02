using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;

namespace SMTPTester
{
    public partial class frmTester : Form
    {
        public frmTester()
        {
            InitializeComponent();

            txtHost.Text = "smtp.gmail.com";
            txtSubject.Text = "SMTP test from SMTPTester";
            txtBody.Text = "This is a test email.";

            txtPopHost.Text = "pop.gmail.com";
            txtImapHost.Text = "imap.gmail.com";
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
