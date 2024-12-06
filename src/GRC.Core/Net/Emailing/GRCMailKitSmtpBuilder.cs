using Abp.MailKit;
using Abp.Net.Mail.Smtp;
using MailKit.Net.Smtp;

namespace GRC.Net.Emailing
{
    public class GRCMailKitSmtpBuilder : DefaultMailKitSmtpBuilder
    {
        public GRCMailKitSmtpBuilder(
            ISmtpEmailSenderConfiguration smtpEmailSenderConfiguration,
            IAbpMailKitConfiguration abpMailKitConfiguration) : base(smtpEmailSenderConfiguration, abpMailKitConfiguration)
        {

        }

        protected override void ConfigureClient(SmtpClient client)
        {
            client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
            client.AuthenticationMechanisms.Remove("XOAUTH2");  //added this line

            base.ConfigureClient(client);
        }
    }
}
