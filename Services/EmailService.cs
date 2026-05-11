using System.Net;
using System.Net.Mail;

namespace ZealEducationManager.Services
{
    public interface IEmailService
    {
        Task SendContactNotificationAsync(string name, string email, string message);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendContactNotificationAsync(string name, string email, string message)
        {
            try
            {
                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var senderPassword = _configuration["EmailSettings:SenderPassword"];
                var adminEmail = _configuration["EmailSettings:AdminEmail"];

                using var client = new SmtpClient(smtpServer, smtpPort);
                client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, "Zeal Institute"),
                    Subject = $"New Contact Message from {name}",
                    Body = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <h2 style='color: #00f3ff;'>📬 New Contact Message</h2>
                            <hr/>
                            <p><strong> Name:</strong> {name}</p>
                            <p><strong> Email:</strong> <a href='mailto:{email}'>{email}</a></p>
                            <p><strong> Message:</strong></p>
                            <div style='background: #f0f0f0; padding: 15px; border-radius: 10px;'>
                                {message}
                            </div>
                            <hr/>
                            <p><a href='https://yourdomain.com/ContactMessages' style='background: #00f3ff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>View in Admin Panel</a></p>
                        </body>
                        </html>
                    ",
                    IsBodyHtml = true
                };

                mailMessage.To.Add(adminEmail);
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // Log error (you can use ILogger here)
                Console.WriteLine($"Email error: {ex.Message}");
            }
        }
    }
}