# Email Sender Test Application

A minimal .NET 8 console application to test SMTP server connectivity and send emails.

## Features

- Simple SMTP email sending without authentication
- Configurable SMTP host and port
- No password required (for testing open SMTP servers)
- Clear console output for debugging

## Configuration

Edit the `appsettings.json` file or modify the values in `Program.cs`:

```json
{
  "SmtpSettings": {
    "Host": "your-smtp-server.com",
    "Port": 25,
    "FromEmail": "test@example.com",
    "ToEmail": "recipient@example.com"
  }
}
```

## Usage

1. Build the application:
   ```bash
   dotnet build
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. The application will attempt to send a test email using the configured SMTP settings.

## Common SMTP Ports

- **25**: Standard SMTP (unencrypted)
- **587**: SMTP with STARTTLS
- **465**: SMTP with SSL/TLS

## Notes

- This application is designed for testing purposes
- No authentication is required (suitable for open SMTP servers)
- SSL/TLS is disabled by default for testing
- Modify the `EmailService.cs` file if you need to enable SSL or add authentication

## Troubleshooting

- Ensure your SMTP server is running and accessible
- Check firewall settings if connecting to remote servers
- Verify the SMTP host and port are correct
- Some SMTP servers may require authentication even for local testing
