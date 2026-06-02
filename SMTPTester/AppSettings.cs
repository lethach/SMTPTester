namespace SMTPTester
{
    internal sealed class AppSettings
    {
        public string SelectedProfileName { get; init; } = "Default";

        public List<ConnectionProfile> Profiles { get; init; } = [];

        public SmtpSettings? Smtp { get; init; }

        public ProtocolSettings? Pop3 { get; init; }

        public ProtocolSettings? Imap { get; init; }
    }

    internal sealed class ConnectionProfile
    {
        public string Name { get; init; } = "Default";

        public bool RememberPasswords { get; init; }

        public SmtpSettings Smtp { get; init; } = new();

        public ProtocolSettings Pop3 { get; init; } = new();

        public ProtocolSettings Imap { get; init; } = new();
    }

    internal sealed class SmtpSettings
    {
        public string Host { get; init; } = string.Empty;

        public int Port { get; init; } = 587;

        public bool EnableSsl { get; init; } = true;

        public string Username { get; init; } = string.Empty;

        public string EncryptedPassword { get; init; } = string.Empty;

        public string From { get; init; } = string.Empty;

        public string To { get; init; } = string.Empty;

        public string Subject { get; init; } = string.Empty;

        public string Body { get; init; } = string.Empty;
    }

    internal sealed class ProtocolSettings
    {
        public string Host { get; init; } = string.Empty;

        public int Port { get; init; }

        public bool EnableSsl { get; init; } = true;

        public string Username { get; init; } = string.Empty;

        public string EncryptedPassword { get; init; } = string.Empty;
    }
}
