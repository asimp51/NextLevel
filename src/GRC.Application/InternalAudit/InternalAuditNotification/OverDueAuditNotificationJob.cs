using Abp;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Localization;
using Abp.Localization.Sources;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading;
using Abp.UI;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Authorization.Users.Importing.Dto;
using GRC.InternalAudit.Dtos;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.Storage;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace GRC.InternalAudit
{
    public class OverDueAuditNotificationJob : AsyncBackgroundJob<OverDueAuditNotificationJobArgs>, ITransientDependency
    {
        private readonly RoleManager _roleManager;
        private readonly IUserListExcelDataReader _userListExcelDataReader;
        private readonly IInvalidUserExporter _invalidUserExporter;
        private readonly IUserPolicy _userPolicy;
        private readonly IEnumerable<IPasswordValidator<User>> _passwordValidators;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IAppNotifier _appNotifier;
        private readonly IBinaryObjectManager _binaryObjectManager;
        private readonly IObjectMapper _objectMapper;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IUserEmailer _userEmailer;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<User, long> _lookup_userRepository;
        public UserManager UserManager { get; set; }
        private readonly ILocalizationManager _localizationManager;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;
        public OverDueAuditNotificationJob(
            RoleManager roleManager,
            IUserListExcelDataReader userListExcelDataReader,
            IInvalidUserExporter invalidUserExporter,
            IUserPolicy userPolicy,
            IEmailSender emailSender,
        IUserEmailer userEmailer,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            IPasswordHasher<User> passwordHasher,
            IAppNotifier appNotifier,
            IBinaryObjectManager binaryObjectManager,
            IObjectMapper objectMapper,
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<User, long> lookup_userRepository,
            ILocalizationManager localizationManager,
            Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _roleManager = roleManager;
            _userListExcelDataReader = userListExcelDataReader;
            _invalidUserExporter = invalidUserExporter;
            _userPolicy = userPolicy;
            _passwordValidators = passwordValidators;
            _passwordHasher = passwordHasher;
            _appNotifier = appNotifier;
            _binaryObjectManager = binaryObjectManager;
            _objectMapper = objectMapper;
            _unitOfWorkManager = unitOfWorkManager;
            _userEmailer = userEmailer;
            _emailSender = emailSender;
            _lookup_userRepository = lookup_userRepository;
            _localizationManager = localizationManager;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task ExecuteAsync(OverDueAuditNotificationJobArgs args)
        {
           
            SendEmailNotification(args);
        }

        private async void SendEmailNotification(OverDueAuditNotificationJobArgs args)
        {
           

                using (var uow = _unitOfWorkManager.Begin())
                {
                using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
                {

                    try
                    {
                        await SendNotificationAsync(args);
                    }
                    catch (UserFriendlyException exception)
                    {

                    }
                    catch (Exception exception)
                    {

                    }
                }

                     uow.Complete();

                 }

            

         
        }

        private async Task SendNotificationAsync(OverDueAuditNotificationJobArgs args)
        {
            
                //   await UserManager.InitializeOptionsAsync(tenantId);
                GRC.Authorization.Users.User usermain = new User();
               
                using (var uow = _unitOfWorkManager.Begin())
                {
                using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
                {

                    //  usermain = await UserManager.GetUserByIdAsync(args.SenderId.Value);

                    string senderemail = "noreply@mynextlevel.online";

                    //var userInfo = _lookup_userRepository.FirstOrDefault(x=>x.Id== args.UserId.Value);
                    var senderUser = await _lookup_userRepository.FirstOrDefaultAsync(args.SenderId.Value);
                    var userInfo = await _lookup_userRepository.FirstOrDefaultAsync(args.UserId.Value);
                   
                        DateTime dueDate = (DateTime)args.InternalAuditSchedule.Date;
                    // Get current date
                    DateTime currentDate = DateTime.Now;
                    
                    // Calculate the difference
                    TimeSpan difference = dueDate - currentDate;
                    int daysRemaining = Math.Abs(difference.Days);
                    string auditTitle;
                    
                    var aduitmessage = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("AuditDueDateNotification");

                    if (args.Tommorow=="No")
                    {
                       //  auditTitle = $"The audit titled <b>\"{args.AuditType}\"</b> that \"{senderUser.FullName}\" assigned to you is now overdue by \"{daysRemaining} day\". Note that this was a \"{(args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" :" ")}\" audit with a due date of \"{args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy")}\". Please report any issue or questions to the audit assignor. ";
                         
                         auditTitle = string.Format(aduitmessage,
                                          args.AuditType,
                                            senderUser.FullName,
                                            daysRemaining,
                                            (args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" : " "),
                                            args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy")
                         );
                    }
                    else
                    {
                        //  auditTitle = $"The audit titled <b>\"{args.AuditType}\"</b> that \"{senderUser.FullName}\" assigned to you is now overdue by \"{daysRemaining} day\". Note that this was a \"{(args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" : " ")}\" audit with a due date of \"{args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy")}\". Please report any issue or questions to the audit assignor. ";
                         auditTitle = string.Format(aduitmessage,
                                     args.AuditType,
                                             senderUser.FullName,
                                             daysRemaining,
                                             (args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" : " "),
                                             args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy")
                          );
                    }
                    var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={(int?)args.InternalAuditSchedule.TenantId}&UserId={args.UserId.Value}";
                    var emailtitle = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("AuditNotification");
                    var auditlogin = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("AuditLogin");

                    //var mailMessage = new StringBuilder();
                    
                    //mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, (int?)args.InternalAuditSchedule.TenantId);
                  
                    //mailMessage.Replace("{EMAIL_TITLE}", emailtitle);
                    //mailMessage.Replace("{FullName}", userInfo.FullName);
                    //mailMessage.Replace("{Priority}", (args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" : " "));
                    //mailMessage.Replace("{Sender}", senderUser.FullName);
                    //mailMessage.Replace("{Date}", args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy"));
                    //mailMessage.Replace("{Audit_Title}", auditTitle);
                    //mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);
                    //mailMessage.Replace("{Audit_Login}", auditlogin);
                    //mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                    //Khubaib Code Start
                    var mailMessage = new StringBuilder();

                    mailMessage.AppendLine("<!DOCTYPE html>");
                    mailMessage.AppendLine("<html>");
                    mailMessage.AppendLine("<head>");
                    mailMessage.AppendLine("    <meta name=\"viewport\" content=\"width=device-width\">");
                    mailMessage.AppendLine("    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\">");
                    mailMessage.AppendLine($"    <title style=\"box-sizing:border-box\">Next Level | {emailtitle}</title>");
                    mailMessage.AppendLine("    <style>");
                    mailMessage.AppendLine("        @media only screen and (max-width: 620px) {");
                    mailMessage.AppendLine("            table[class=body] h1 {");
                    mailMessage.AppendLine("                font-size: 28px !important;");
                    mailMessage.AppendLine("                margin-bottom: 10px !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] p,");
                    mailMessage.AppendLine("            table[class=body] ul,");
                    mailMessage.AppendLine("            table[class=body] ol,");
                    mailMessage.AppendLine("            table[class=body] td,");
                    mailMessage.AppendLine("            table[class=body] span,");
                    mailMessage.AppendLine("            table[class=body] a {");
                    mailMessage.AppendLine("                font-size: 16px !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .wrapper,");
                    mailMessage.AppendLine("            table[class=body] .article {");
                    mailMessage.AppendLine("                padding: 0px !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .content {");
                    mailMessage.AppendLine("                padding: 0px !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .container {");
                    mailMessage.AppendLine("                padding: 0 !important;");
                    mailMessage.AppendLine("                width: 100% !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .main {");
                    mailMessage.AppendLine("                border-left-width: 0 !important;");
                    mailMessage.AppendLine("                border-radius: 0 !important;");
                    mailMessage.AppendLine("                border-right-width: 0 !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .btn table {");
                    mailMessage.AppendLine("                width: 100% !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .btn a {");
                    mailMessage.AppendLine("                width: 100% !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            table[class=body] .img-responsive {");
                    mailMessage.AppendLine("                height: auto !important;");
                    mailMessage.AppendLine("                max-width: 100% !important;");
                    mailMessage.AppendLine("                width: auto !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("        }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("        @media all {");
                    mailMessage.AppendLine("            .ExternalClass {");
                    mailMessage.AppendLine("                width: 100%;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            .ExternalClass,");
                    mailMessage.AppendLine("            .ExternalClass p,");
                    mailMessage.AppendLine("            .ExternalClass span,");
                    mailMessage.AppendLine("            .ExternalClass font,");
                    mailMessage.AppendLine("            .ExternalClass td,");
                    mailMessage.AppendLine("            .ExternalClass div {");
                    mailMessage.AppendLine("                line-height: 100%;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            .apple-link a {");
                    mailMessage.AppendLine("                color: inherit !important;");
                    mailMessage.AppendLine("                font-family: inherit !important;");
                    mailMessage.AppendLine("                font-size: inherit !important;");
                    mailMessage.AppendLine("                font-weight: inherit !important;");
                    mailMessage.AppendLine("                line-height: inherit !important;");
                    mailMessage.AppendLine("                text-decoration: none !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            .btn-primary table td:hover {");
                    mailMessage.AppendLine("                background-color: #d5075d !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("            .btn-primary a:hover {");
                    mailMessage.AppendLine("                background-color: #d5075d !important;");
                    mailMessage.AppendLine("                border-color: #d5075d !important;");
                    mailMessage.AppendLine("            }");
                    mailMessage.AppendLine("        }");
                    mailMessage.AppendLine("    </style>");
                    mailMessage.AppendLine("</head>");
                    mailMessage.AppendLine("<body class style=\"background-color: #eaebed; font-family: sans-serif; -webkit-font-smoothing: antialiased; font-size: 14px; line-height: 1.4; margin: 0; padding: 0; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%;\">");
                    mailMessage.AppendLine("    <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"body\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; background-color: #eaebed; width: 100%;\" width=\"100%\" bgcolor=\"#eaebed\">");
                    mailMessage.AppendLine("        <tr>");
                    mailMessage.AppendLine("            <td style=\"font-family: sans-serif; font-size: 14px; vertical-align: top;\" valign=\"top\">&nbsp;</td>");
                    mailMessage.AppendLine("            <td class=\"container\" style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; display: block; max-width: 580px; padding: 0px; width: 580px; Margin: 0 auto;\" width=\"580\" valign=\"top\">");
                    mailMessage.AppendLine("                <div class=\"header\" style=\"padding: 20px 0 0;\">");
                    mailMessage.AppendLine("                    <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                        <tr>");
                    mailMessage.AppendLine("                            <td class=\"align-center\" style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; text-align: center;\" valign=\"top\" align=\"center\">");
                    mailMessage.AppendLine($"                                <a href=\"https://mynextlevel.online\" style=\"color: #ec0867; text-decoration: underline;\"><img src=\"{logoUrl}\" height=\"40\" alt=\"Postdrop\" style=\"border: none; -ms-interpolation-mode: bicubic; max-width: 100%;\"></a>");
                    mailMessage.AppendLine("                            </td>");
                    mailMessage.AppendLine("                        </tr>");
                    mailMessage.AppendLine("                        <tr style=\"background-color: #341f97; font-weight: 700; box-sizing: border-box; border-color: inherit; border-style: solid; border-width: 0\">");
                    mailMessage.AppendLine("                            <td class=\"text-center pb-4\"");
                    mailMessage.AppendLine("                                style=\"box-sizing:border-box;border-color:inherit;border-style:solid;border-width:0;padding-bottom:1.5rem!important;text-align:center!important\">");
                    mailMessage.AppendLine($"                                <p class=\"email-title\"");
                    mailMessage.AppendLine("                                   style=\"box-sizing:border-box;margin-top:20px;margin-bottom:10px;font-size:22px;color:#fff;padding-top:12px;text-align:center!important\">");
                    mailMessage.AppendLine($"                                    {emailtitle}");
                    mailMessage.AppendLine("                                </p>");
                    mailMessage.AppendLine("                            </td>");
                    mailMessage.AppendLine("                        </tr>");
                    mailMessage.AppendLine("                    </table>");
                    mailMessage.AppendLine("                </div>");
                    mailMessage.AppendLine("                <div class=\"content\" style=\"box-sizing: border-box; display: block; Margin: 0 auto; max-width: 580px;\">");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                    <!-- START CENTERED WHITE CONTAINER -->");
                    mailMessage.AppendLine("                    <!--<span class=\"preheader\" style=\"color: transparent; display: none; height: 0; max-height: 0; max-width: 0; opacity: 0; overflow: hidden; mso-hide: all; visibility: hidden; width: 0;\">This is preheader text. Some clients will show this text as a preview.</span>-->");
                    mailMessage.AppendLine("                    <table role=\"presentation\" class=\"main\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; background: #ffffff; border-radius: 3px; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                        <!-- START MAIN CONTENT AREA -->");
                    mailMessage.AppendLine("                        <tr>");
                    mailMessage.AppendLine("                            <td class=\"wrapper\" style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; box-sizing: border-box; padding: 20px;\" valign=\"top\">");
                    mailMessage.AppendLine("                                <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                                    <tr>");
                    mailMessage.AppendLine("                                        <td style=\"font-family: sans-serif; font-size: 14px; vertical-align: top;\" valign=\"top\">");
                    mailMessage.AppendLine($"                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">Hi {userInfo.FullName},</p>");
                    mailMessage.AppendLine($"                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">");
                    mailMessage.AppendLine($"                                                {auditTitle}");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("                                            <!--<p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px; color: #222!important\">");
                    mailMessage.AppendLine("                                                To view the audit details, please login to the NEXT");
                    mailMessage.AppendLine("        LEVEL application through the following link:");
                    mailMessage.AppendLine("                                            </p>-->");
                    mailMessage.AppendLine("                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px; color: #222!important\">");
                    mailMessage.AppendLine("                                               ");
                    mailMessage.AppendLine($"                                                {auditlogin}");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("                                            <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"btn btn-primary\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; box-sizing: border-box; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                                                <tbody>");
                    mailMessage.AppendLine("                                                    <tr>");
                    mailMessage.AppendLine("                                                        <td align=\"left\" style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; padding-bottom: 15px;\" valign=\"top\">");
                    mailMessage.AppendLine("                                                            <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: auto; width: auto;\">");
                    mailMessage.AppendLine("                                                                <tbody>");
                    mailMessage.AppendLine("                                                                    <tr>");
                    mailMessage.AppendLine("                                                                        <td style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; border-radius: 5px; text-align: center; background-color: #341f97;\" valign=\"top\" align=\"center\" bgcolor=\"#341f97\"> <a href=\"https://mynextlevel.online\" target=\"_blank\" style=\"border: solid 1px #ec0867; border-radius: 5px; box-sizing: border-box; cursor: pointer; display: inline-block; font-size: 14px; font-weight: bold; margin: 0; padding: 12px 25px; text-decoration: none; text-transform: capitalize; background-color: #341f97; border-color: #341f97; color: #ffffff;\">Click Here</a> </td>");
                    mailMessage.AppendLine("                                                                    </tr>");
                    mailMessage.AppendLine("                                                                </tbody>");
                    mailMessage.AppendLine("                                                            </table>");
                    mailMessage.AppendLine("                                                        </td>");
                    mailMessage.AppendLine("                                                    </tr>");
                    mailMessage.AppendLine("                                                </tbody>");
                    mailMessage.AppendLine("                                            </table>");
                    mailMessage.AppendLine("                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px; color: #222 !important\">Or</p>");
                    mailMessage.AppendLine("                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px; color: #222 !important\">");
                    mailMessage.AppendLine("                                                If the button above does not work, paste this link");
                    mailMessage.AppendLine("                                                into your web browser:");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("                                            <a href=\"#\"");
                    mailMessage.AppendLine("                                               class=\"link-block\"");
                    mailMessage.AppendLine("                                               style=\"box-sizing:border-box;color:#341f97;text-decoration:none;transition:color .4s,background-color .4s,border .4s,box-shadow .4s;display:block;word-break:break-all\">https://mynextlevel.online</a>");
                    mailMessage.AppendLine("                                        </td>");
                    mailMessage.AppendLine("                                    </tr>");
                    mailMessage.AppendLine("                                </table>");
                    mailMessage.AppendLine("                            </td>");
                    mailMessage.AppendLine("                        </tr>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                        <!-- END MAIN CONTENT AREA -->");
                    mailMessage.AppendLine("                    </table>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                    <table class=\"mcnFollowBlock\" style=\"mso-table-lspace: 0pt;mso-table-rspace: 0pt;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%;\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
                    mailMessage.AppendLine("                        <tbody class=\"mcnFollowBlockOuter\">");
                    mailMessage.AppendLine("                            <tr>");
                    mailMessage.AppendLine("                                <td style=\"font-size: 14px; vertical-align: top; padding: 9px; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\" class=\"mcnFollowBlockInner\" valign=\"top\" align=\"center\">");
                    mailMessage.AppendLine("                                    <table class=\"mcnFollowContentContainer\" style=\"width: 100%; min-width: 100%; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%;\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
                    mailMessage.AppendLine("                                        <tbody>");
                    mailMessage.AppendLine("                                            <tr>");
                    mailMessage.AppendLine("                                                <td style=\"font-size: 14px; vertical-align: top; padding-left: 9px; padding-right: 9px; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\" align=\"center\" valign=\"top\">");
                    mailMessage.AppendLine("                                                    <table style=\"width: 100%; min-width: 100%; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%;\" class=\"mcnFollowContent\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
                    mailMessage.AppendLine("                                                        <tbody>");
                    mailMessage.AppendLine("                                                            <tr>");
                    mailMessage.AppendLine("                                                                <td style=\"font-size: 14px; vertical-align: top; padding-top: 9px; padding-right: 9px; padding-left: 9px; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\" valign=\"top\" align=\"center\">");
                    mailMessage.AppendLine("                                                                    <table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\" style=\"mso-table-lspace: 0pt;mso-table-rspace: 0pt;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                                                                        <tbody>");
                    mailMessage.AppendLine("                                                                            <tr>");
                    mailMessage.AppendLine("                                                                                <td valign=\"top\" align=\"center\" style=\"font-size: 14px; vertical-align: top; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\">");
                    mailMessage.AppendLine("                                                                                 ");
                    mailMessage.AppendLine("                                                                                    <table style=\"mso-table-lspace: 0pt;mso-table-rspace: 0pt;-ms-text-size-adjust: 100%;-webkit-text-size-adjust: 100%;\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"left\" width=\"100%\">");
                    mailMessage.AppendLine("                                                                                        <tbody>");
                    mailMessage.AppendLine("                                                                                            <tr>");
                    mailMessage.AppendLine("                                                                                                <td style=\"font-size: 14px; vertical-align: top; padding-right: 10px; padding-bottom: 9px; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\" class=\"mcnFollowContentItemContainer\" valign=\"top\">");
                    mailMessage.AppendLine("                                                                                                    <table class=\"mcnFollowContentItem\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"min-width: 100%; width: 100%; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%;\">");
                    mailMessage.AppendLine("                                                                                                        <tbody>");
                    mailMessage.AppendLine("                                                                                                            <tr>");
                    mailMessage.AppendLine("                                                                                                                <td style=\"font-size: 14px; vertical-align: top; padding-top: 5px; padding-right: 10px; padding-bottom: 5px; padding-left: 9px; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\" valign=\"top\" align=\"left\">");
                    mailMessage.AppendLine("                                                                                                                    <table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"left\" style=\"min-width: 100%; width: 100%; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%;\">");
                    mailMessage.AppendLine("                                                                                                                        <tbody>");
                    mailMessage.AppendLine("                                                                                                                            <tr>");
                    mailMessage.AppendLine("                                                                                                                                <td colspan=\"5\" class=\"mcnFollowIconContent\" padding-right=\"10px\" width=\"24\" valign=\"top\" align=\"center\" style=\"font-size: 14px; vertical-align: top; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; font-family: 'Fira Sans', sans-serif;\">");
                    mailMessage.AppendLine("                                                                                                                                    <a padding-right=\"20px\" href=\"https://www.facebook.com/thinkprox/\" target=\"_blank\" style=\"color: #ec0867; text-decoration: underline; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; display: inline-block !important;\"><img src=\"https://mynextlevel.online/Images/socials/color-facebook-48.png\" alt=\"Facebook\" style=\"max-width: 100%; display: block; border: 0; height: auto; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic;\" class=\"\" width=\"24\" height=\"24\"></a>");
                    mailMessage.AppendLine("                                                                                                                                    <a padding-right=\"20px\" href=\"https://x.com/ThinkProx/\" target=\"_blank\" style=\"color: #ec0867; text-decoration: underline; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; display: inline-block !important; \"><img src=\"https://mynextlevel.online/Images/socials/color-twitter-48.png\" alt=\"Twitter\" style=\"max-width: 100%; display: block; border: 0; height: auto; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic;\" class=\"\" width=\"24\" height=\"24\"></a>");
                    mailMessage.AppendLine("                                                                                                                                    <a padding-right=\"20px\" href=\"mailto:sales@thinkprox.com\" target=\"_blank\" style=\"color: #ec0867; text-decoration: underline; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; display: inline-block !important; \"><img src=\"https://mynextlevel.online/Images/socials/color-forwardtofriend-48.png\" alt=\"Email\" style=\"max-width: 100%; display: block; border: 0; height: auto; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic;\" class=\"\" width=\"24\" height=\"24\"></a>");
                    mailMessage.AppendLine("                                                                                                                                    <a padding-right=\"20px\" href=\"https://www.linkedin.com/company/thinkprox\" target=\"_blank\" style=\"color: #ec0867; text-decoration: underline; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; display: inline-block !important; \"><img src=\"https://mynextlevel.online/Images/socials/color-linkedin-48.png\" alt=\"LinkedIn\" style=\"max-width: 100%; display: block; border: 0; height: auto; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic;\" class=\"\" width=\"24\" height=\"24\"></a>");
                    mailMessage.AppendLine("                                                                                                                                    <a padding-right=\"20px\" href=\"https://www.youtube.com/@thinkprox2994\" target=\"_blank\" style=\"color: #ec0867; text-decoration: underline; mso-line-height-rule: exactly; -ms-text-size-adjust: 100%; -webkit-text-size-adjust: 100%; display: inline-block !important; \"><img src=\"https://mynextlevel.online/Images/socials/color-youtube-48.png\" alt=\"YouTube\" style=\"max-width: 100%; display: block; border: 0; height: auto; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic;\" class=\"\" width=\"24\" height=\"24\"></a>");
                    mailMessage.AppendLine("                                                                                                                                </td>");
                    mailMessage.AppendLine("                                                                                                                            </tr>");
                    mailMessage.AppendLine("                                                                                                                        </tbody>");
                    mailMessage.AppendLine("                                                                                                                    </table>");
                    mailMessage.AppendLine("                                                                                                                </td>");
                    mailMessage.AppendLine("                                                                                                            </tr>");
                    mailMessage.AppendLine("                                                                                                        </tbody>");
                    mailMessage.AppendLine("                                                                                                    </table>");
                    mailMessage.AppendLine("                                                                                                </td>");
                    mailMessage.AppendLine("                                                                                            </tr>");
                    mailMessage.AppendLine("                                                                                        </tbody>");
                    mailMessage.AppendLine("                                                                                    </table>");
                    mailMessage.AppendLine("                                                                                </td>");
                    mailMessage.AppendLine("                                                                            </tr>");
                    mailMessage.AppendLine("                                                                        </tbody>");
                    mailMessage.AppendLine("                                                                    </table>");
                    mailMessage.AppendLine("                                                                </td>");
                    mailMessage.AppendLine("                                                            </tr>");
                    mailMessage.AppendLine("                                                        </tbody>");
                    mailMessage.AppendLine("                                                    </table>");
                    mailMessage.AppendLine("                                                </td>");
                    mailMessage.AppendLine("                                            </tr>");
                    mailMessage.AppendLine("                                        </tbody>");
                    mailMessage.AppendLine("                                    </table>");
                    mailMessage.AppendLine("                                </td>");
                    mailMessage.AppendLine("                            </tr>");
                    mailMessage.AppendLine("                        </tbody>");
                    mailMessage.AppendLine("                    </table>                    ");
                    mailMessage.AppendLine("    <!-- START FOOTER -->");
                    mailMessage.AppendLine("                    <div class=\"footer\" style=\"clear: both; Margin-top: 10px; text-align: center; width: 100%;\">");
                    mailMessage.AppendLine("                        <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                          ");
                    mailMessage.AppendLine("                            <tr>");
                    mailMessage.AppendLine("                                <td class=\"content-block powered-by\" style=\"font-family: sans-serif; vertical-align: top; padding-bottom: 10px; padding-top: 10px; color: #9a9ea6; font-size: 12px; text-align: center;\" valign=\"top\" align=\"center\">");
                    mailMessage.AppendLine($"                                    Copyright © {DateTime.Now.Year.ToString()} <a href=\"https://mynextlevel.online\" style=\"color: #9a9ea6; font-size: 12px; text-align: center; text-decoration: none;\">");
                    mailMessage.AppendLine("                                        Next Level. All rights");
                    mailMessage.AppendLine("                                        reserved.");
                    mailMessage.AppendLine("                                    </a>");
                    mailMessage.AppendLine("                                </td>");
                    mailMessage.AppendLine("                            </tr>");
                    mailMessage.AppendLine("                        </table>");
                    mailMessage.AppendLine("                    </div>");
                    mailMessage.AppendLine("                    <!-- END FOOTER -->");
                    mailMessage.AppendLine("                    <!-- END CENTERED WHITE CONTAINER -->");
                    mailMessage.AppendLine("                </div>");
                    mailMessage.AppendLine("            </td>");
                    mailMessage.AppendLine("            <td style=\"font-family: sans-serif; font-size: 14px; vertical-align: top;\" valign=\"top\">&nbsp;</td>");
                    mailMessage.AppendLine("        </tr>");
                    mailMessage.AppendLine("    </table>");
                    mailMessage.AppendLine("</body>");
                    mailMessage.AppendLine("</html>");
                    //Khubaib Code End
                    MailMessage mail = new MailMessage
                    {
                        Subject = emailtitle,
                        Body = mailMessage.ToString(),
                        IsBodyHtml = true,
                        To = { userInfo.EmailAddress },
                        From = new MailAddress(senderemail)
                    };


                    await _emailSender.SendAsync(mail);

                }                    
                    uow.Complete();
                }
            }

                
        }
       
    }





