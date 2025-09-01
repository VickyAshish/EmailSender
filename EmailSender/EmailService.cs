using System.Net.Mail;
using System.Net;

namespace EmailSender;

public class EmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;

    public EmailService(string smtpHost, int smtpPort = 25)
    {
        _smtpHost = smtpHost;
        _smtpPort = smtpPort;
    }

    public async Task<bool> SendEmailAsync(string from, string to, string subject, string body)
    {
        try
        {
            using var client = new SmtpClient(_smtpHost, _smtpPort);
            
            // Configure for no authentication
            client.UseDefaultCredentials = false;
            client.Credentials = null;
            
            // For testing purposes, allow untrusted certificates
            client.EnableSsl = false;
            
            var message = new MailMessage
            {
                From = new MailAddress(from),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };
            
            message.To.Add(to);
            
            Console.WriteLine($"Attempting to send email via {_smtpHost}:{_smtpPort}");
            Console.WriteLine($"From: {from}");
            Console.WriteLine($"To: {to}");
            Console.WriteLine($"Subject: {subject}");
            
            await client.SendMailAsync(message);
            
            Console.WriteLine("Email sent successfully!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send email: {ex.Message}");
            return false;
        }
    }
}
