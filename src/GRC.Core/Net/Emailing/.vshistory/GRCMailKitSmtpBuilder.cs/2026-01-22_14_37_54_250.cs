using Abp.MailKit;
using Abp.Net.Mail.Smtp;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;
using Abp.Net.Mail;
using Azure.Communication.Email;
using Azure;



namespace GRC.Net.Emailing
{
    public class GRCMailKitSmtpBuilder : DefaultMailKitSmtpBuilder
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public GRCMailKitSmtpBuilder(
            ISmtpEmailSenderConfiguration smtpEmailSenderConfiguration,
            IAbpMailKitConfiguration abpMailKitConfiguration,
            IWebHostEnvironment hostingEnvironment)
            : base(smtpEmailSenderConfiguration, abpMailKitConfiguration)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        protected override void ConfigureClient(SmtpClient client)
        {
            // Remove XOAUTH2 to prevent authentication issues
            if (client.AuthenticationMechanisms.Contains("XOAUTH2"))
            {
                client.AuthenticationMechanisms.Remove("XOAUTH2");
            }

            // Only bypass certificate validation in non-production
            if (!_hostingEnvironment.IsProduction())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
            }

            base.ConfigureClient(client);

            // Configure timeout based on environment
            client.Timeout = _hostingEnvironment.IsDevelopment() ? 15000 : 30000;

            // Log the configuration (optional)
        }
    }
}
