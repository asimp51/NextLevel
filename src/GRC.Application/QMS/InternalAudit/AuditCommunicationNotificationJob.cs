using Abp;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace GRC.QMS.InternalAudit
{
    /// <summary>
    /// Background job for sending audit communication notifications via email
    /// </summary>
    public class AuditCommunicationNotificationJob : AsyncBackgroundJob<AuditCommunicationNotificationJobArgs>, ITransientDependency
    {
        private readonly IAppNotifier _appNotifier;
        private readonly IEmailSender _emailSender;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly UserManager _userManager;
        private readonly IUserEmailer _userEmailer;

        public AuditCommunicationNotificationJob(
            IAppNotifier appNotifier,
            IEmailSender emailSender,
            IUnitOfWorkManager unitOfWorkManager,
            UserManager userManager,
            IUserEmailer userEmailer)
        {
            _appNotifier = appNotifier;
            _emailSender = emailSender;
            _unitOfWorkManager = unitOfWorkManager;
            _userManager = userManager;
            _userEmailer = userEmailer;
        }

        protected override async Task ExecuteAsync(AuditCommunicationNotificationJobArgs args)
        {
            await SendEmailNotificationAsync(args);
        }

        private async Task SendEmailNotificationAsync(AuditCommunicationNotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        // Get sender and receiver users
                        var sender = await _userManager.GetUserByIdAsync(args.SenderId);
                        var receiver = await _userManager.GetUserByIdAsync(args.ReceiverId);

                        if (sender == null || receiver == null)
                        {
                            return;
                        }

                        // Build email body
                        var mailMessage = new StringBuilder();
                        mailMessage.Append("<!DOCTYPE html>");
                        mailMessage.Append("<html>");
                        mailMessage.Append("<head>");
                        mailMessage.Append("<style>");
                        mailMessage.Append("body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }");
                        mailMessage.Append(".container { max-width: 600px; margin: 0 auto; padding: 20px; }");
                        mailMessage.Append(".header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }");
                        mailMessage.Append(".content { background: #f9f9f9; padding: 20px; border: 1px solid #ddd; }");
                        mailMessage.Append(".info-box { background: white; padding: 15px; margin: 10px 0; border-left: 4px solid #667eea; }");
                        mailMessage.Append(".label { font-weight: bold; color: #555; }");
                        mailMessage.Append(".value { color: #333; margin-left: 10px; }");
                        mailMessage.Append(".message-box { background: #fff3cd; padding: 15px; margin: 15px 0; border-left: 4px solid #ffc107; }");
                        mailMessage.Append(".footer { text-align: center; padding: 20px; color: #777; font-size: 12px; }");
                        mailMessage.Append(".button { display: inline-block; padding: 12px 30px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; margin: 15px 0; }");
                        mailMessage.Append("</style>");
                        mailMessage.Append("</head>");
                        mailMessage.Append("<body>");
                        mailMessage.Append("<div class='container'>");

                        // Header
                        mailMessage.Append("<div class='header'>");
                        mailMessage.Append("<h2 style='color: #ffffff; margin: 0;'>🔔 Audit Communication</h2>");
                        mailMessage.Append("</div>");

                        // Content
                        mailMessage.Append("<div class='content'>");
                        mailMessage.Append($"<p>Hello <strong>{receiver.FullName}</strong>,</p>");
                        mailMessage.Append($"<p>You have received a new communication from <strong>{sender.FullName}</strong> regarding an audit question.</p>");

                        // Audit Details
                        mailMessage.Append("<div class='info-box'>");
                        mailMessage.Append($"<div><span class='label'>Audit Plan:</span><span class='value'>{args.AuditPlanName}</span></div>");
                        mailMessage.Append($"<div><span class='label'>Clause/Process:</span><span class='value'>{args.ClauseOrProcess}</span></div>");
                        if (!string.IsNullOrEmpty(args.QuestionText))
                        {
                            mailMessage.Append($"<div><span class='label'>Question:</span><span class='value'>{args.QuestionText}</span></div>");
                        }
                        mailMessage.Append($"<div><span class='label'>From:</span><span class='value'>{sender.FullName} ({sender.EmailAddress})</span></div>");
                        mailMessage.Append($"<div><span class='label'>Date:</span><span class='value'>{args.CommunicationData.CreatedDate:yyyy-MM-dd HH:mm}</span></div>");
                        mailMessage.Append("</div>");

                        // Message
                        mailMessage.Append("<div class='message-box'>");
                        mailMessage.Append("<div class='label'>Message:</div>");
                        mailMessage.Append($"<p>{args.CommunicationData.Message}</p>");
                        mailMessage.Append("</div>");

                        // Files (if any)
                        if (args.CommunicationData.Files != null && args.CommunicationData.Files.Any())
                        {
                            mailMessage.Append("<div class='info-box'>");
                            mailMessage.Append("<div class='label'>Attached Files:</div>");
                            mailMessage.Append("<ul>");
                            foreach (var file in args.CommunicationData.Files)
                            {
                                mailMessage.Append($"<li>{file.FileName}</li>");
                            }
                            mailMessage.Append("</ul>");
                            mailMessage.Append("</div>");
                        }

                        mailMessage.Append("<p>Please log in to the system to view and respond to this communication.</p>");
                        mailMessage.Append("</div>");

                        // Footer
                        mailMessage.Append("<div class='footer'>");
                        mailMessage.Append("<p>This is an automated notification from Next Level.</p>");
                        mailMessage.Append($"<p>&copy; {DateTime.Now.Year} Next Level. All rights reserved.</p>");
                        mailMessage.Append("</div>");

                        mailMessage.Append("</div>");
                        mailMessage.Append("</body>");
                        mailMessage.Append("</html>");

                        // Send email
                        var mail = new MailMessage
                        {
                            Subject = $"New Audit Communication - {args.AuditPlanName}",
                            Body = mailMessage.ToString(),
                            IsBodyHtml = true,
                            To = { receiver.EmailAddress },
                            From = new MailAddress(sender.EmailAddress, sender.FullName)
                        };

                        await _emailSender.SendAsync(mail);
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't throw to prevent job retry loops
                        Console.WriteLine($"Error sending audit communication email: {ex.Message}");
                    }
                }
                await uow.CompleteAsync();
            }
        }
    }
}
