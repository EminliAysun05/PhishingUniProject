using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using MailKit.Net.Smtp;



namespace FishingUniProject.Services
{
    public class EmailService
    {
        private readonly string _email = "aysunae@code.edu.az"; // Gmail hesabın
        private readonly string _appPassword = "hmce esff hfgy pggm"; // Gmail App Password

        // Tək email göndərmək
        public void Send(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_email));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();

            // === DEVELOPMENT ONLY: bypass sertifikat yoxlaması ===
            // Yalnız lokal / test üçün: productionda bu sətiri çıxar!
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
            {
                smtp.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            }
            // ======================================================

            smtp.Connect("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            smtp.Authenticate(_email, _appPassword);
            smtp.Send(email);
            smtp.Disconnect(true);
        }

        // Birdən çox email göndərmək
        public void Send(List<string> toEmails, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_email));

            foreach (var to in toEmails)
            {
                email.To.Add(MailboxAddress.Parse(to));
            }

            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();

            // === DEVELOPMENT ONLY: bypass sertifikat yoxlaması ===
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
            {
                smtp.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            }
            // ======================================================

            smtp.Connect("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            smtp.Authenticate(_email, _appPassword);
            smtp.Send(email);
            smtp.Disconnect(true);
        }

    }
}
