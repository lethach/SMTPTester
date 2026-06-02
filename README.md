# SMTPTester

SMTPTester is a lightweight Windows Forms application for testing SMTP, POP3, and IMAP servers.

It targets **.NET 10** and provides a simple desktop UI to:

- send a test email through SMTP
- test POP3 login
- test IMAP login
- review connection and error logs directly in the app

## Features

### SMTP
- Configure host, port, SSL, username, and password
- Enter From, To, Subject, and Body
- Send a test email
- View timestamped log output

### POP3
- Configure host, port, SSL, username, and password
- Test POP3 authentication
- View timestamped log output

### IMAP
- Configure host, port, SSL, username, and password
- Test IMAP authentication
- View timestamped log output

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio 2026 or newer with Windows Forms support

## Build

Open the solution or project in Visual Studio and run the project.

Or use the .NET CLI:

```powershell
dotnet build
```

## Run

```powershell
dotnet run --project .\SMTPTester\SMTPTester.csproj
```

## Default server examples

Common defaults you can try:

- SMTP: `smtp.gmail.com` / port `587` / SSL enabled
- POP3: `pop.gmail.com` / port `995` / SSL enabled
- IMAP: `imap.gmail.com` / port `993` / SSL enabled

Actual settings depend on your mail provider.

## Notes

- Some providers require an app password instead of the normal account password.
- POP3 and IMAP tests currently verify connection and login flow.
- SMTP uses the built-in .NET mail client to send a real test message.
- For SSL testing, certificate validation is currently permissive for connectivity testing purposes.

## Project structure

- `SMTPTester/Program.cs` - application entry point
- `SMTPTester/frmTester.cs` - form logic
- `SMTPTester/frmTester.Designer.cs` - form UI layout

## License

This project is licensed under the MIT License. See the `LICENSE` file for details.

## Publish as open source

Recommended steps:

1. Create a new public repository on GitHub.
2. Commit the project files.
3. Push the repository.
4. Keep the `README.md` and `LICENSE` files in the repository root.
