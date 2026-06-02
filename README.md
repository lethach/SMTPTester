# SMTPTester

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Windows](https://img.shields.io/badge/platform-Windows-0078D6?logo=windows)](https://www.microsoft.com/windows)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

SMTPTester là ứng dụng WinForms gọn nhẹ để kiểm tra **SMTP**, **POP3** và **IMAP** trên **.NET 10**.

SMTPTester is a lightweight WinForms app for testing **SMTP**, **POP3**, and **IMAP** on **.NET 10**.

## Features

- Send test email with SMTP
- Test POP3 login
- Test IMAP login
- Save multiple profiles in JSON
- Encrypt saved passwords per Windows user
- Import, export, and duplicate profiles

## Screenshots

### SMTP
![SMTP tab](SMTPTester/ScreenShots/screenshot1.png)

### POP3
![POP3 tab](SMTPTester/ScreenShots/screenshot2.png)

### IMAP
![IMAP tab](SMTPTester/ScreenShots/screenshot3.png)

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio 2026 or newer with Windows Forms support

## Build

```powershell
dotnet build
```

## Run

```powershell
dotnet run --project .\SMTPTester\SMTPTester.csproj
```

## Default server examples

- SMTP: `smtp.gmail.com` / port `587` / SSL enabled
- POP3: `pop.gmail.com` / port `995` / SSL enabled
- IMAP: `imap.gmail.com` / port `993` / SSL enabled

Actual settings depend on your mail provider.

## Notes

- Some providers require an app password instead of the normal account password.
- POP3 and IMAP currently test connection and login flow.
- SMTP sends a real test message using the built-in .NET mail client.
- SSL certificate validation is currently permissive for connectivity testing.

## Project structure

- `SMTPTester/Program.cs` - application entry point
- `SMTPTester/frmTester.cs` - form logic
- `SMTPTester/frmTester.Designer.cs` - form UI layout
- `SMTPTester/AppSettings.cs` - profile and settings models

## License

This project is licensed under the MIT License. See the `LICENSE` file for details.
