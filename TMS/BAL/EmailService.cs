//using MailKit.Net.Smtp;
using MimeKit;
using System.Net;
using System.Net.Mail;

namespace TMS.BAL
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        public EmailService(IConfiguration config, IWebHostEnvironment environment)
        {
            _config = config;
            _environment = environment;
        }
        public async Task SendEmailAsync(IEnumerable<string> users, string subject, string templateName, Dictionary<string, string> variables)
        {
            var body = TemplateBuilder(templateName, variables);

            using var message = new MailMessage();
            message.From = new MailAddress(_config["SMTP:EMAIL"]!, "TMS");
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;
            foreach (var user in users)          
            {
                message.Bcc.Add(new MailAddress(user));
            }
            using var client = new SmtpClient(_config["SMTP:HOST"], int.Parse(_config["SMTP:PORT"]!))
            {
                Credentials = new NetworkCredential(_config["SMTP:EMAIL"], _config["SMTP:PASSWORD"]),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
        }

        private string TemplateBuilder(string templateName,Dictionary<string,string> varibles) {
            var path = Path.Combine(_environment.ContentRootPath, "EmailTemplates", templateName + ".html");
            var template = File.ReadAllText(path);
            foreach (var keyVal in varibles) {
                template = template.Replace($"{{{{{keyVal.Key}}}}}",keyVal.Value);
            }
            return template;
        }
    }
}
