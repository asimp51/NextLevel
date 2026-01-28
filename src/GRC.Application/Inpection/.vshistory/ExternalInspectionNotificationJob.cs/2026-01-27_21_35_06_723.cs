using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Net.Mail;
using GRC.Authorization.Users;
using GRC.Url;
using System;
using System.Text;
using System.Threading.Tasks;

namespace GRC.Inpection
{
    /// <summary>
    /// Background job for sending external inspection access notifications via email
    /// </summary>
    public class ExternalInspectionNotificationJob : AsyncBackgroundJob<ExternalInspectionNotificationJobArgs>, ITransientDependency
    {
        private readonly IEmailSender _emailSender;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly UserManager _userManager;
        private readonly IWebUrlService _webUrlService;

        public ExternalInspectionNotificationJob(
            IEmailSender emailSender,
            IUnitOfWorkManager unitOfWorkManager,
            UserManager userManager,
            IWebUrlService webUrlService)
        {
            _emailSender = emailSender;
            _unitOfWorkManager = unitOfWorkManager;
            _userManager = userManager;
            _webUrlService = webUrlService;
        }

        protected override async Task ExecuteAsync(ExternalInspectionNotificationJobArgs args)
        {
            await SendEmailNotificationAsync(args);
        }

        private async Task SendEmailNotificationAsync(ExternalInspectionNotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        // Build external access URL
                        var baseUrl = _webUrlService.GetSiteRootAddress();
                        var accessUrl = $"{baseUrl.TrimEnd('/')}/ExternalInspection?token={args.AccessToken}";

                        // Build email body
                        var mailMessage = new StringBuilder();
                        mailMessage.Append("<!DOCTYPE html>");
                        mailMessage.Append("<html>");
                        mailMessage.Append("<head>");
                        mailMessage.Append("<style>");
                        mailMessage.Append("body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; background-color: #f4f4f4; margin: 0; padding: 0; }");
                        mailMessage.Append(".container { max-width: 600px; margin: 20px auto; background: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1); }");
                        mailMessage.Append(".header { background: linear-gradient(135deg, #1e3a5f 0%, #0f172a 100%); color: white; padding: 30px; text-align: center; }");
                        mailMessage.Append(".header h1 { margin: 0; font-size: 24px; }");
                        mailMessage.Append(".header p { margin: 10px 0 0; opacity: 0.9; font-size: 14px; }");
                        mailMessage.Append(".content { padding: 30px; }");
                        mailMessage.Append(".info-box { background: #f8fafc; padding: 20px; margin: 20px 0; border-left: 4px solid #2563eb; border-radius: 0 8px 8px 0; }");
                        mailMessage.Append(".info-box h3 { margin: 0 0 10px; color: #1e3a5f; font-size: 16px; }");
                        mailMessage.Append(".info-item { margin: 8px 0; }");
                        mailMessage.Append(".label { font-weight: 600; color: #64748b; font-size: 12px; text-transform: uppercase; }");
                        mailMessage.Append(".value { color: #1e293b; margin-left: 10px; }");
                        mailMessage.Append(".message-box { background: #fef3c7; padding: 15px; margin: 20px 0; border-left: 4px solid #f59e0b; border-radius: 0 8px 8px 0; }");
                        mailMessage.Append(".button { display: inline-block; padding: 14px 40px; background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%); color: white !important; text-decoration: none; border-radius: 8px; margin: 20px 0; font-weight: 600; font-size: 16px; }");
                        mailMessage.Append(".button:hover { background: linear-gradient(135deg, #1d4ed8 0%, #1e40af 100%); }");
                        mailMessage.Append(".expiry { background: #fee2e2; color: #991b1b; padding: 10px 15px; border-radius: 6px; font-size: 13px; display: inline-block; margin: 15px 0; }");
                        mailMessage.Append(".footer { text-align: center; padding: 20px; background: #f8fafc; color: #64748b; font-size: 12px; }");
                        mailMessage.Append(".footer a { color: #2563eb; text-decoration: none; }");
                        mailMessage.Append("</style>");
                        mailMessage.Append("</head>");
                        mailMessage.Append("<body>");
                        mailMessage.Append("<div class='container'>");

                        // Header
                        mailMessage.Append("<div class='header'>");
                        mailMessage.Append("<h1>Non-Conformity Response Required</h1>");
                        mailMessage.Append("<p>Next Level Platform</p>");
                        mailMessage.Append("</div>");

                        // Content
                        mailMessage.Append("<div class='content'>");
                        mailMessage.Append($"<p>Hello <strong>{args.VendorName}</strong>,</p>");
                        mailMessage.Append("<p>You have been requested to respond to a Non-Conformity finding. Please review the details below and provide your response through our secure portal.</p>");

                        // Inspection Details
                        mailMessage.Append("<div class='info-box'>");
                        mailMessage.Append("<h3>Non-Conformity Details</h3>");
                        mailMessage.Append($"<div class='info-item'><span class='label'>Inspection:</span><span class='value'>{args.InspectionTitle}</span></div>");
                        mailMessage.Append($"<div class='info-item'><span class='label'>NC ID:</span><span class='value'>{args.NcId}</span></div>");
                        mailMessage.Append($"<div class='info-item'><span class='label'>Sent By:</span><span class='value'>{args.SentByName}</span></div>");
                        mailMessage.Append($"<div class='info-item'><span class='label'>Date:</span><span class='value'>{args.SentAt:MMMM dd, yyyy}</span></div>");
                        mailMessage.Append("</div>");

                        // Custom Message if provided
                        if (!string.IsNullOrEmpty(args.Message))
                        {
                            mailMessage.Append("<div class='message-box'>");
                            mailMessage.Append("<strong>Message from " + args.SentByName + ":</strong><br/>");
                            mailMessage.Append(args.Message);
                            mailMessage.Append("</div>");
                        }

                        // What's Required
                        mailMessage.Append("<div class='info-box'>");
                        mailMessage.Append("<h3>What's Required</h3>");
                        mailMessage.Append("<ul style='margin: 0; padding-left: 20px;'>");
                        mailMessage.Append("<li>Review the non-conformity details</li>");
                        mailMessage.Append("<li>Communicate with the inspection team</li>");
                        mailMessage.Append("<li>Upload supporting evidence/documents</li>");
                        if (args.RequiresRootCause)
                        {
                            mailMessage.Append("<li><strong>Submit Root Cause Analysis</strong> (Required)</li>");
                        }
                        mailMessage.Append("</ul>");
                        mailMessage.Append("</div>");

                        // Access Button
                        mailMessage.Append("<div style='text-align: center;'>");
                        mailMessage.Append($"<a href='{accessUrl}' class='button'>Access Portal</a>");
                        mailMessage.Append("</div>");

                        // Expiry Notice
                        mailMessage.Append($"<div class='expiry'>⚠️ This access link expires on {args.ExpiresAt:MMMM dd, yyyy}</div>");

                        // Security Notice
                        mailMessage.Append("<p style='font-size: 13px; color: #64748b;'>");
                        mailMessage.Append("🔒 <strong>Security Notice:</strong> This link is unique to you. Do not share it with others. ");
                        mailMessage.Append("All activities are logged for audit purposes.");
                        mailMessage.Append("</p>");

                        mailMessage.Append("</div>");

                        // Footer
                        mailMessage.Append("<div class='footer'>");
                        mailMessage.Append("<p>This is an automated message from the Next Level Platform.</p>");
                        mailMessage.Append("<p>If you have questions, please contact the person who sent this request.</p>");
                        mailMessage.Append("</div>");

                        mailMessage.Append("</div>");
                        mailMessage.Append("</body>");
                        mailMessage.Append("</html>");

                        // Send to primary vendor email
                        await _emailSender.SendAsync(
                            to: args.VendorEmail,
                            subject: $"[Action Required] Non-Conformity Response - {args.InspectionTitle}",
                            body: mailMessage.ToString(),
                            isBodyHtml: true
                        );

                        // Send to additional emails if any
                        if (args.AdditionalEmails != null && args.AdditionalEmails.Count > 0)
                        {
                            foreach (var email in args.AdditionalEmails)
                            {
                                if (!string.IsNullOrWhiteSpace(email))
                                {
                                    await _emailSender.SendAsync(
                                        to: email.Trim(),
                                        subject: $"[Action Required] Non-Conformity Response - {args.InspectionTitle}",
                                        body: mailMessage.ToString(),
                                        isBodyHtml: true
                                    );
                                }
                            }
                        }

                        await uow.CompleteAsync();
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error sending external inspection notification email: {ex.Message}", ex);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Arguments for the external inspection notification job
    /// </summary>
    public class ExternalInspectionNotificationJobArgs
    {
        public int? TenantId { get; set; }
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public string NcId { get; set; }
        public string NcDescription { get; set; }
        public int? VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public System.Collections.Generic.List<string> AdditionalEmails { get; set; }
        public string AccessToken { get; set; }
        public string Message { get; set; }
        public bool RequiresRootCause { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public long? SentByUserId { get; set; }
        public string SentByName { get; set; }
    }
}
