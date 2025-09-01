using EmailSender;

Console.WriteLine("Email Sender Test Application");
Console.WriteLine("==============================");

// Configuration - modify these values for your SMTP server
string smtpHost = "localhost"; // Change this to your SMTP server hostname/IP
int smtpPort = 25;             // Change this to your SMTP server port
string fromEmail = "test@example.com";
string toEmail = "recipient@example.com";

Console.WriteLine($"SMTP Host: {smtpHost}");
Console.WriteLine($"SMTP Port: {smtpPort}");
Console.WriteLine();

// Create email service
var emailService = new EmailService(smtpHost, smtpPort);

// Test email
var subject = "Test Email from .NET 8";
var body = "This is a test email sent from the .NET 8 Email Sender application.";

Console.WriteLine("Sending test email...");
Console.WriteLine();

var result = await emailService.SendEmailAsync(fromEmail, toEmail, subject, body);

Console.WriteLine();
if (result)
{
    Console.WriteLine("✅ Email test completed successfully!");
}
else
{
    Console.WriteLine("❌ Email test failed. Check the error message above.");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
