using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Localization;
using Abp.Localization.Sources;
using Abp.Net.Mail;
using Abp.Runtime.Security;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.MultiTenancy;
using System;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GRC.Authorization.Users.UserNotification
{
    /// <summary>
    /// Background job for sending user-related email notifications
    /// (activation, password reset, email change request)
    /// </summary>
    public class UserNotificationJob : AsyncBackgroundJob<UserNotificationJobArgs>, ITransientDependency
    {
        private readonly IUserEmailer _userEmailer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<User, long> _userRepository;
        private readonly ILocalizationManager _localizationManager;
        private readonly IRepository<Tenant> _tenantRepository;
        private readonly ICurrentUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IEmailSender _emailSender;
        public UserManager UserManager { get; set; }
        private string _emailButtonStyle =
           "padding-left: 30px; padding-right: 30px; padding-top: 12px; padding-bottom: 12px; color: #ffffff; background-color: #00bb77; font-size: 14pt; text-decoration: none;";
        private string _emailButtonColor = "#00bb77";

        public UserNotificationJob(
            IUserEmailer userEmailer,
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<User, long> userRepository,
            ILocalizationManager localizationManager,
             IRepository<Tenant> tenantRepository,
            ICurrentUnitOfWorkProvider unitOfWorkProvider,
             IEmailSender emailSender)
        {
            _userEmailer = userEmailer;
            _unitOfWorkManager = unitOfWorkManager;
            _userRepository = userRepository;
            _localizationManager = localizationManager;
            _tenantRepository = tenantRepository;
            _unitOfWorkProvider = unitOfWorkProvider;
            _emailSender = emailSender;
        }

        protected override async Task ExecuteAsync(UserNotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        var user = await _userRepository.FirstOrDefaultAsync(args.UserId);
                        if (user == null)
                        {
                            Logger.Warn($"User not found for notification. UserId: {args.UserId}");
                            return;
                        }

                        //switch (args.NotificationType)
                        //{
                        //    case UserNotificationJobArgs.EmailActivation:
                        //        await _userEmailer.SendEmailActivationLinkAsync(user, args.Link, args.PlainPassword);
                        //        break;

                        //    case UserNotificationJobArgs.PasswordReset:
                        //        await _userEmailer.SendPasswordResetLinkAsync(user, args.Link);
                        //        break;

                        //    case UserNotificationJobArgs.EmailChangeRequest:
                        //        await _userEmailer.SendEmailChangeRequestLinkAsync(user, args.NewEmailAddress, args.Link);
                        //        break;

                        //    default:
                        //        Logger.Warn($"Unknown notification type: {args.NotificationType}");
                        //        break;
                        //}
                        switch (args.NotificationType)
                        {
                            case UserNotificationJobArgs.EmailActivation:
                                await SendEmailActivationNotification(user, args);
                                break;

                            case UserNotificationJobArgs.PasswordReset:
                                await SendPasswordResetNotification(user, args);
                                break;

                            case UserNotificationJobArgs.EmailChangeRequest:
                                await SendEmailChangeRequestNotification(user, args);
                                break;

                            default:
                                Logger.Warn($"Unknown notification type: {args.NotificationType}");
                                break;
                        }

                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error sending user notification email. UserId: {args.UserId}, Type: {args.NotificationType}", ex);
                    }
                }

                await uow.CompleteAsync();
            }
       
    }
        private async Task SendEmailActivationNotification(User user, UserNotificationJobArgs args)
        {
            if (user.EmailConfirmationCode.IsNullOrEmpty())
            {
                throw new Exception("EmailConfirmationCode should be set in order to send email activation link.");
            }

            var link = args.Link.Replace("{userId}", user.Id.ToString());
            link = link.Replace("{confirmationCode}", Uri.EscapeDataString(user.EmailConfirmationCode));

            if (user.TenantId.HasValue)
            {
                link = link.Replace("{tenantId}", user.TenantId.ToString());
            }

            link = EncryptQueryParameters(link);

            var tenancyName = GetTenancyNameOrNull(user.TenantId);
            //var emailTemplate = GetTitleAndSubTitle(user.TenantId, L("EmailActivation_Title"), L("EmailActivation_SubTitle"));
            var passwordResetEmail_Title = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailActivation_Title");
            var passwordResetEmail_SubTitle = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailActivation_SubTitle");
            var emailTemplate = GetTitleAndSubTitle(user.TenantId, passwordResetEmail_Title, passwordResetEmail_SubTitle);

            var title = emailTemplate.Title;
            var subTitle = emailTemplate.SubTitle;

            var mailMessage = new StringBuilder();
            var nameSurnameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("NameSurname");
            var TenancyNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("TenancyName");
            var userNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("UserName");
            var password = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Password");
            var emailActivation_ClickTheLinkBelowToVerifyYourEmail = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailActivation_ClickTheLinkBelowToVerifyYourEmail");
            var verify = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Verify");
            var emailMessage_CopyTheLinkBelowToYourBrowser = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailMessage_CopyTheLinkBelowToYourBrowser");
            var emailActivation_Subject = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailActivation_Subject");

            mailMessage.AppendLine("<b>" + nameSurnameL + "</b>: " + user.Name + " " + user.Surname + "<br />");

            if (!tenancyName.IsNullOrEmpty())
            {
                mailMessage.AppendLine("<b>" + TenancyNameL + "</b>: " + tenancyName + "<br />");
            }

            mailMessage.AppendLine("<b>" + userNameL + "</b>: " + user.UserName + "<br />");

            if (!args.PlainPassword.IsNullOrEmpty())
            {
                mailMessage.AppendLine("<b>" + password + "</b>: " + args.PlainPassword + "<br />");
            }

            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine(emailActivation_ClickTheLinkBelowToVerifyYourEmail + "<br /><br />");
            mailMessage.AppendLine("<a style=\"" + _emailButtonStyle + "\" bg-color=\"" + _emailButtonColor + "\" href=\"" + link + "\">" + verify + "</a>");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<span style=\"font-size: 9pt;\">" + emailMessage_CopyTheLinkBelowToYourBrowser + "</span><br />");
            mailMessage.AppendLine("<span style=\"font-size: 8pt;\">" + link + "</span>");

            var template = BuildEmailTemplate(title, subTitle, mailMessage.ToString());

            await _emailSender.SendAsync(new MailMessage
            {
                To = { user.EmailAddress },
                Subject = emailActivation_Subject,
                Body = template,
                IsBodyHtml = true
            });
        }

        private async Task SendPasswordResetNotification(User user, UserNotificationJobArgs args)
        {
            var resetLink = args.Link;
            resetLink = resetLink.Replace("{userId}", user.Id.ToString());
            resetLink = resetLink.Replace("{resetCode}", Uri.EscapeDataString(user.PasswordResetCode));

            if (user.TenantId.HasValue)
            {
                resetLink = resetLink.Replace("{tenantId}", user.TenantId.ToString());
            }

            resetLink = EncryptQueryParameters(resetLink);

            var tenancyName = GetTenancyNameOrNull(user.TenantId);
            var passwordResetEmail_Title = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("PasswordResetEmail_Title");
            var passwordResetEmail_SubTitle = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("PasswordResetEmail_SubTitle");
            var emailTemplate = GetTitleAndSubTitle(user.TenantId, passwordResetEmail_Title, passwordResetEmail_SubTitle);
           
            var title = emailTemplate.Title;
            var subTitle = emailTemplate.SubTitle;

            var mailMessage = new StringBuilder();
            var nameSurnameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("NameSurname");
            var TenancyNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("TenancyName");
            var userNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("UserName");
            var emailpasswordReset = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("PasswordResetEmail_ClickTheLinkBelowToResetYourPassword");
            var rest = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Reset");
            var emailMessageCopyLink = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailMessage_CopyTheLinkBelowToYourBrowser");
            var passwordResetEmail_Subject = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("PasswordResetEmail_Subject");


            mailMessage.AppendLine("<b>" + nameSurnameL + "</b>: " + user.Name + " " + user.Surname + "<br />");

            if (!tenancyName.IsNullOrEmpty())
            {
                mailMessage.AppendLine("<b>" + TenancyNameL + "</b>: " + tenancyName + "<br />");
            }

            mailMessage.AppendLine("<b>" + userNameL + "</b>: " + user.UserName + "<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine(emailpasswordReset + "<br /><br />");
            mailMessage.AppendLine("<a style=\"" + _emailButtonStyle + "\" bg-color=\"" + _emailButtonColor + "\" href=\"" + resetLink + "\">" + rest + "</a>");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<span style=\"font-size: 9pt;\">" + emailMessageCopyLink + "</span><br />");
            mailMessage.AppendLine("<span style=\"font-size: 8pt;\">" + resetLink + "</span>");
            ////
           
            var template = BuildEmailTemplate(title, subTitle, mailMessage.ToString());
           
            await _emailSender.SendAsync(new MailMessage
            {
                To = { user.EmailAddress },
                Subject = passwordResetEmail_Subject,
                Body = template,
                IsBodyHtml = true
            });
        }
        private async Task SendEmailChangeRequestNotification(User user, UserNotificationJobArgs args)
        {
            var link = args.Link.Replace("{userId}", user.Id.ToString());
            link = link.Replace("{emailAddress}", Uri.EscapeDataString(args.NewEmailAddress));
            link = link.Replace("{oldMailAddress}", Uri.EscapeDataString(user.EmailAddress));

            if (user.TenantId.HasValue)
            {
                link = link.Replace("{tenantId}", user.TenantId.ToString());
            }

            link = EncryptQueryParameters(link);

            var tenancyName = GetTenancyNameOrNull(user.TenantId);
            var emailChangeRequest_Title = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailChangeRequest_Title");
            var emailChangeRequest_SubTitle = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailChangeRequest_SubTitle");
            var emailTemplate = GetTitleAndSubTitle(user.TenantId, emailChangeRequest_Title, emailChangeRequest_SubTitle);

            var title = emailTemplate.Title;
            var subTitle = emailTemplate.SubTitle;

            var mailMessage = new StringBuilder();
            var nameSurnameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("NameSurname");
            var TenancyNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("TenancyName");
            var userNameL = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("UserName");
            var newEmailAddress = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("NewEmailAddress");
            var emailChangeRequest_ClickTheLinkBelowToChangeYourEmail = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailChangeRequest_ClickTheLinkBelowToChangeYourEmail");
            var verify = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Verify");
            var emailMessage_CopyTheLinkBelowToYourBrowser = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailMessage_CopyTheLinkBelowToYourBrowser");
            var emailChangeRequest_Subject = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("EmailChangeRequest_Subject");

            mailMessage.AppendLine("<b>" + nameSurnameL + "</b>: " + user.Name + " " + user.Surname + "<br />");

            if (!tenancyName.IsNullOrEmpty())
            {
                mailMessage.AppendLine("<b>" + TenancyNameL + "</b>: " + tenancyName + "<br />");
            }

            mailMessage.AppendLine("<b>" + userNameL + "</b>: " + user.UserName + "<br />");
            mailMessage.AppendLine("<b>" + newEmailAddress + "</b>: " + args.NewEmailAddress + "<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine(emailChangeRequest_ClickTheLinkBelowToChangeYourEmail + "<br /><br />");
            mailMessage.AppendLine("<a style=\"" + _emailButtonStyle + "\" bg-color=\"" + _emailButtonColor +
                                "\" href=\"" + link + "\">" + verify + "</a>");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<br />");
            mailMessage.AppendLine("<span style=\"font-size: 9pt;\">" +
                                emailMessage_CopyTheLinkBelowToYourBrowser + "</span><br />");
            mailMessage.AppendLine("<span style=\"font-size: 8pt;\">" + link + "</span>");
            
            var template = BuildEmailTemplate(title, subTitle, mailMessage.ToString());
      //      template.Replace("{EMAIL_BODY}", mailMessage.ToString());
            await _emailSender.SendAsync(new MailMessage
            {
                To = { user.EmailAddress },
                Subject = emailChangeRequest_Subject,
                Body = template.ToString(),
                IsBodyHtml = true
            });
        }

        private string BuildEmailTemplate(string title, string subTitle, string mailMessage)
        {
            var template = new StringBuilder();
            template.AppendLine("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\" \"http://www.w3.org/TR/html4/loose.dtd\">");
            template.AppendLine("<html style=\"-webkit-text-size-adjust: none;-ms-text-size-adjust: none;\">");
            template.AppendLine("<head>");
            template.AppendLine("    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            template.AppendLine($"    <title>Next Level | {title}</title>");
            template.AppendLine("</head>");
            template.AppendLine("<body style=\"padding: 0px; margin: 0px;\">");
            template.AppendLine("    <div id=\"mailsub\" class=\"notification\" align=\"center\">");
            template.AppendLine("        <table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("            <tr>");
            template.AppendLine("                <td align=\"center\" bgcolor=\"#eff3f8\">");
            template.AppendLine("");
            template.AppendLine("                    <!--[if gte mso 10]>");
            template.AppendLine("                    <table width=\"680\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                    <tr><td>");
            template.AppendLine("                    <![endif]-->");
            template.AppendLine("                    <table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" class=\"table_width_100\" width=\"100%\" style=\"max-width: 680px;\">");
            template.AppendLine("                        <!--header -->");
            template.AppendLine("                        <tr>");
            template.AppendLine("                            <td align=\"center\" bgcolor=\"#eff3f8\">");
            template.AppendLine("                                <!-- padding --><div style=\"height: 20px; line-height: 20px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                <table width=\"96%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                    <tr>");
            template.AppendLine("                                        <td align=\"left\">");
            template.AppendLine("                                            <!--Item -->");
            template.AppendLine("                                            <div class=\"mob_center_bl\" style=\"float: left; display: inline-block; width: 115px;\">");
            template.AppendLine("                                                <table class=\"mob_center\" width=\"115\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" align=\"left\" style=\"border-collapse: collapse;\">");
            template.AppendLine("                                                    <tr>");
            template.AppendLine("                                                        <td align=\"left\" valign=\"middle\">");
            template.AppendLine("                                                            <!-- padding --><div style=\"height: 20px; line-height: 20px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                                            <table width=\"115\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                                                <tr>");
            template.AppendLine("                                                                    <td align=\"left\" valign=\"top\" class=\"mob_center\">");
            template.AppendLine("                                                                        <a href=\"#\" target=\"_blank\" style=\"color: #596167; font-family: Arial, Helvetica, sans-serif; font-size: 13px;\">");
            template.AppendLine("                                                                            <font face=\"Arial, Helvetica, sans-seri; font-size: 13px;\" size=\"3\" color=\"#596167\">");
            template.AppendLine("                                                                                <img src=\"https://mynextlevel.online/Common/Images/thinkproxlogo.png\" width=\"168\" height=\"33\" alt=\"Next Level\" border=\"0\" style=\"display: block;\">");
            template.AppendLine("                                                                            </font>");
            template.AppendLine("                                                                        </a>");
            template.AppendLine("                                                                    </td>");
            template.AppendLine("                                                                </tr>");
            template.AppendLine("                                                            </table>");
            template.AppendLine("                                                        </td>");
            template.AppendLine("                                                    </tr>");
            template.AppendLine("                                                </table>");
            template.AppendLine("                                            </div><!-- Item END-->");
            template.AppendLine("                                            <!--[if gte mso 10]>");
            template.AppendLine("                                                </td>");
            template.AppendLine("                                                <td align=\"right\">");
            template.AppendLine("                                            <![endif]-->");
            template.AppendLine("                                            <!--");
            template.AppendLine("");
            template.AppendLine("                                            Item -->");
            template.AppendLine("                                            <div class=\"mob_center_bl\" style=\"float: right; display: inline-block; width: 88px;\">");
            template.AppendLine("                                                <table width=\"88\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" align=\"right\" style=\"border-collapse: collapse;\">");
            template.AppendLine("                                                    <tr>");
            template.AppendLine("                                                        <td align=\"right\" valign=\"middle\">");
            template.AppendLine("                                                            <!-- padding --><div style=\"height: 20px; line-height: 20px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                                            <table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                                                <tr>");
            template.AppendLine("                                                                    <td align=\"right\">");
            template.AppendLine("                                                                        <!--social -->");
            template.AppendLine("                                                                        <div class=\"mob_center_bl\" style=\"width: 88px;\">");
            template.AppendLine("                                                                            <table border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                                                                <tr>");
            template.AppendLine("                                                                                    <td width=\"39\" align=\"center\" style=\"line-height: 19px;\">");
            template.AppendLine("                                                                                        <a href=\"https://twitter.com/ThinkProx\" target=\"_blank\" style=\"color: #596167; font-family: Arial, Helvetica, sans-serif; font-size: 12px;\">");
            template.AppendLine("                                                                                            <font face=\"Arial, Helvetica, sans-serif\" size=\"2\" color=\"#596167\">");
            template.AppendLine("                                                                                                <img src=\"data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAABmElEQVR4Ae3OvUvVcRjG4ScTo0WSloiQIoLEoGhyDRTX6GWJEImWQKIQGrIhoheioNaGKGhpiKCh/yADKUJqcJLGoMheDkJx1KdrjDie8/tyzhkCb7ju+RMb21gnd/LZUj+nucNtTtFPANBLEOH+NUyU4gzfSAC+MEGwgynurRdwmGVGiAIXyBYWWKPGvvUCpkl+MkpUMESdrOAzE5xlvFHATZKkzgw9RBN3yYpWSF6wuVHAeRKAdxwh1vGaLPCUPqJRwG5WyQbmmGSA+Ms8WdEim4jGAfCYbKLOWx4wwwJZ0QeiWcBBdjJHdsFsq4Cr1HjDdsGTVgFjZBddbBXQwzzZJYeaB8AwX8kOWyRaB8B+XpEddKUkYIRpXrJGtuk9feUBcJxPZDH4zhBRGgCwhaM8Jwv8YoxoN2AbN/hNVlRjnCgJ6CXYyh6O8ZAaWWCeA0RpwCCPWCVLscQl+ojSAIC9XOMj2cIKs5yjn4D2AgAGOcE0N7nPdaYYZYAA2g8o998HbAT8AXjZKQTgI9L4AAAAAElFTkSuQmCC\" width=\"19\" height=\"16\" alt=\"Twitter\" border=\"0\" style=\"display: block;\">");
            template.AppendLine("                                                                                            </font>");
            template.AppendLine("                                                                                        </a>");
            template.AppendLine("                                                                                    </td>");
            template.AppendLine("                                                                                </tr>");
            template.AppendLine("                                                                            </table>");
            template.AppendLine("                                                                        </div>");
            template.AppendLine("                                                                        <!--social END-->");
            template.AppendLine("                                                                    </td>");
            template.AppendLine("                                                                </tr>");
            template.AppendLine("                                                            </table>");
            template.AppendLine("                                                        </td>");
            template.AppendLine("                                                    </tr>");
            template.AppendLine("                                                </table>");
            template.AppendLine("                                            </div><!-- Item END-->");
            template.AppendLine("                                        </td>");
            template.AppendLine("                                    </tr>");
            template.AppendLine("                                </table>");
            template.AppendLine("                                <!-- padding --><div style=\"height: 30px; line-height: 30px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                            </td>");
            template.AppendLine("                        </tr>");
            template.AppendLine("                        <!--header END-->");
            template.AppendLine("                        <!--content 1 -->");
            template.AppendLine("                        <tr>");
            template.AppendLine("                            <td align=\"center\" bgcolor=\"#ffffff\">");
            template.AppendLine("                                <table width=\"90%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                    <tr>");
            template.AppendLine("                                        <td align=\"center\">");
            template.AppendLine("                                            <!-- padding --><div style=\"height: 100px; line-height: 100px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                            <div style=\"line-height: 44px;\">");
            template.AppendLine("                                                <font face=\"Arial, Helvetica, sans-serif\" size=\"5\" color=\"#57697e\" style=\"font-size: 34px;\">");
            template.AppendLine("                                                    <span style=\"font-family: Arial, Helvetica, sans-serif; font-size: 34px; color: #57697e;\">");
            template.AppendLine($"                                                        {title}");
            template.AppendLine("                                                    </span>");
            template.AppendLine("                                                </font>");
            template.AppendLine("                                            </div>");
            template.AppendLine("                                            <!-- padding --><div style=\"height: 30px; line-height: 30px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                        </td>");
            template.AppendLine("                                    </tr>");
            template.AppendLine("                                    <tr>");
            template.AppendLine("                                        <td align=\"center\">");
            template.AppendLine("                                            <div style=\"line-height: 30px;\">");
            template.AppendLine("                                                <font face=\"Arial, Helvetica, sans-serif\" size=\"5\" color=\"#4db3a4\" style=\"font-size: 17px;\">");
            template.AppendLine("                                                    <span style=\"font-family: Arial, Helvetica, sans-serif; font-size: 17px; color: #4db3a4;\">");
            template.AppendLine($"                                                        {subTitle}");
            template.AppendLine("                                                    </span>");
            template.AppendLine("                </font>");
            template.AppendLine("                                            </div>");
            template.AppendLine("                                            <!-- padding --><div style=\"height: 35px; line-height: 35px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                        </td>");
            template.AppendLine("                                    </tr>");
            template.AppendLine("                                    <tr>");
            template.AppendLine("                                        <td align=\"center\">");
            template.AppendLine("                                            <table width=\"80%\" align=\"center\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                                <tr>");
            template.AppendLine("                                                    <td align=\"center\">");
            template.AppendLine("                                                        <div style=\"line-height: 24px;\">");
            template.AppendLine("                                                            <font face=\"Arial, Helvetica, sans-serif\" size=\"4\" color=\"#57697e\" style=\"font-size: 16px;\">");
            template.AppendLine("                                                                <span style=\"font-family: Arial, Helvetica, sans-serif; font-size: 15px; color: #57697e;\">");
            template.AppendLine($"                                                                    {mailMessage}");
            template.AppendLine("                                                                </span>");
            template.AppendLine("                                                            </font>");
            template.AppendLine("                                                        </div>");
            template.AppendLine("                                                    </td>");
            template.AppendLine("                                                </tr>");
            template.AppendLine("                                            </table>");
            template.AppendLine("                                            <!-- padding --><div style=\"height: 45px; line-height: 45px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                                        </td>");
            template.AppendLine("                                    </tr>");
            template.AppendLine("                                </table>");
            template.AppendLine("                            </td>");
            template.AppendLine("                        </tr>");
            template.AppendLine("                        <!--content 1 END-->");
            template.AppendLine("                        <!--footer -->");
            template.AppendLine("                        <tr>");
            template.AppendLine("                            <td class=\"iage_footer\" align=\"center\" bgcolor=\"#eff3f8\">");
            template.AppendLine("                                <!-- padding --><div style=\"height: 40px; line-height: 40px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("");
            template.AppendLine("                                <table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            template.AppendLine("                                    <tr>");
            template.AppendLine("                                        <td align=\"center\">");
            template.AppendLine("                                            <font face=\"Arial, Helvetica, sans-serif\" size=\"3\" color=\"#96a5b5\" style=\"font-size: 13px;\">");
            template.AppendLine("                                                <span style=\"font-family: Arial, Helvetica, sans-serif; font-size: 13px; color: #96a5b5;\">");
            template.AppendLine($"                                                    {DateTime.Now.Year} &copy; Next Level.");
            template.AppendLine("                                                </span>");
            template.AppendLine("                                            </font>");
            template.AppendLine("                                        </td>");
            template.AppendLine("                                    </tr>");
            template.AppendLine("                                </table>");
            template.AppendLine("");
            template.AppendLine("                                <!-- padding --><div style=\"height: 50px; line-height: 50px; font-size: 10px;\">&nbsp;</div>");
            template.AppendLine("                            </td>");
            template.AppendLine("                        </tr>");
            template.AppendLine("                        <!--footer END-->");
            template.AppendLine("                    </table>");
            template.AppendLine("                    <!--[if gte mso 10]>");
            template.AppendLine("                    </td></tr>");
            template.AppendLine("                    </table>");
            template.AppendLine("                    <![endif]-->");
            template.AppendLine("");
            template.AppendLine("                </td>");
            template.AppendLine("            </tr>");
            template.AppendLine("        </table>");
            template.AppendLine("");
            template.AppendLine("    </div>");
            template.AppendLine("</body>");
            template.AppendLine("</html>");

            return template.ToString();
        }
        private string GetTenancyNameOrNull(int? tenantId)
        {
            if (tenantId == null)
            {
                return null;
            }

            using (_unitOfWorkProvider.Current.SetTenantId(null))
            {
                return _tenantRepository.Get(tenantId.Value).TenancyName;
            }
        }
        private string EncryptQueryParameters(string link, string encrptedParameterName = "c")
        {
            if (!link.Contains("?"))
            {
                return link;
            }

            var basePath = link.Substring(0, link.IndexOf('?'));
            var query = link.Substring(link.IndexOf('?')).TrimStart('?');

            return basePath + "?" + encrptedParameterName + "=" + HttpUtility.UrlEncode(SimpleStringCipher.Instance.Encrypt(query));
        }
        private (string Title, string SubTitle) GetTitleAndSubTitle(int? tenantId, string title, string subTitle)
        {
            return (title, subTitle);
        }
    }
}
// Method to build the email template as StringBuilder line by line
