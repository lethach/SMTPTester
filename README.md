# SMTPTester

SMTPTester là ứng dụng Windows Forms nhỏ gọn dùng để kiểm tra các giao thức email phổ biến gồm **SMTP**, **POP3** và **IMAP** trên **.NET 10**.

SMTPTester is a lightweight Windows Forms application for testing **SMTP**, **POP3**, and **IMAP** servers on **.NET 10**.

## Chức năng / Features

### SMTP
- Cấu hình host, port, SSL, username và password
- Nhập From, To, Subject và Body
- Gửi email test
- Xem log có timestamp trực tiếp trên giao diện

- Configure host, port, SSL, username, and password
- Enter From, To, Subject, and Body
- Send a test email
- View timestamped log output

### POP3
- Cấu hình host, port, SSL, username và password
- Kiểm tra đăng nhập POP3
- Xem log trực tiếp trên giao diện

- Configure host, port, SSL, username, and password
- Test POP3 authentication
- View timestamped log output

### IMAP
- Cấu hình host, port, SSL, username và password
- Kiểm tra đăng nhập IMAP
- Xem log trực tiếp trên giao diện

- Configure host, port, SSL, username, and password
- Test IMAP authentication
- View timestamped log output

## Yêu cầu / Requirements

- Windows
- .NET 10 SDK
- Visual Studio 2026 hoặc mới hơn / or newer with Windows Forms support

## Cách build / Build

Mở project bằng Visual Studio và chạy trực tiếp, hoặc dùng .NET CLI:

Open the project in Visual Studio and run it, or use the .NET CLI:

```powershell
dotnet build
```

## Cách chạy / Run

```powershell
dotnet run --project .\SMTPTester\SMTPTester.csproj
```

## Thông số mặc định / Default server examples

- SMTP: `smtp.gmail.com` / port `587` / SSL enabled
- POP3: `pop.gmail.com` / port `995` / SSL enabled
- IMAP: `imap.gmail.com` / port `993` / SSL enabled

Thông số thực tế phụ thuộc vào nhà cung cấp email của bạn.

Actual settings depend on your mail provider.

## Lưu ý / Notes

- Một số nhà cung cấp yêu cầu **app password** thay vì mật khẩu tài khoản thông thường.
- POP3 và IMAP hiện tập trung vào kiểm tra kết nối và đăng nhập.
- SMTP sử dụng mail client tích hợp của .NET để gửi email test thực tế.
- Việc kiểm tra SSL hiện đang cho phép xác thực chứng chỉ ở mức dễ dãi để phục vụ test kết nối.

- Some providers require an app password instead of the normal account password.
- POP3 and IMAP tests currently verify connection and login flow.
- SMTP uses the built-in .NET mail client to send a real test message.
- SSL certificate validation is currently permissive for connectivity testing purposes.

## Cấu trúc project / Project structure

- `SMTPTester/Program.cs` - application entry point
- `SMTPTester/frmTester.cs` - form logic
- `SMTPTester/frmTester.Designer.cs` - form UI layout

## Giấy phép / License

Dự án được phát hành theo giấy phép **MIT**.

This project is licensed under the MIT License. See the `LICENSE` file for details.
