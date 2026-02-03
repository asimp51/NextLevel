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
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Authorization.Users.Importing.Dto;
using GRC.InternalAudit.Dtos;
using GRC.MRM.Dtos;
using GRC.MultiTenancy.Dto;
using GRC.Notifications;
using GRC.Storage;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using PayPalCheckoutSdk.Orders;
using Stripe;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GRC.MultiTenancy
{
    public class DueTanentSubscriptionNotificationJob : AsyncBackgroundJob<OverDueTanentSubscriptionNotificationJobArgs>, ITransientDependency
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

        public DueTanentSubscriptionNotificationJob(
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
            IRepository<User, long> lookup_userRepository)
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
        }

        protected override async Task ExecuteAsync(OverDueTanentSubscriptionNotificationJobArgs args)
        {
           
            SendEmailNotification(args);
        }

        private async void SendEmailNotification(OverDueTanentSubscriptionNotificationJobArgs args)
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

        private async Task SendNotificationAsync(OverDueTanentSubscriptionNotificationJobArgs args)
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
                   
                    string tanentexpiryitle;
                   
                    tanentexpiryitle = $"This is an automated notification regarding your NEXT LEVEL subscription for account: <b>\"{args.Tenants.Name}\"</b>.";


                    var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={(int?)args.TenantId}&UserId={args.UserId.Value}";
                    //var mailMessage = new StringBuilder();

                    //mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, (int?)args.TenantId);
                  
                    //mailMessage.Replace("{EMAIL_TITLE}", "NEXT LEVEL");
                    //mailMessage.Replace("{FullName}", userInfo.FullName);
                    //mailMessage.Replace("{Days}", args.Days);
                    //mailMessage.Replace("{Sender}", senderUser.FullName);
                    //mailMessage.Replace("{Date}", args.Tenants.SubscriptionEndDateUtc.Value.Date.ToString("dd/MM/yyyy"));
                    //mailMessage.Replace("{Task_Title}", tanentexpiryitle);
                    //mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);

                    //mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                    var mailMessage = new StringBuilder();

                    mailMessage.AppendLine("<!DOCTYPE html>");
                    mailMessage.AppendLine("<html>");
                    mailMessage.AppendLine("<head>");
                    mailMessage.AppendLine("    <meta name=\"viewport\" content=\"width=device-width\">");
                    mailMessage.AppendLine("    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\">");
                    mailMessage.AppendLine($"    <title style=\"box-sizing:border-box\">Next Level | NEXT LEVEL</title>");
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
                    mailMessage.AppendLine("            .warning {");
                    mailMessage.AppendLine("                background-color: #fef3c7 !important;");
                    mailMessage.AppendLine("                border-left: 4px solid #f59e0b !important;");
                    mailMessage.AppendLine("                padding: 15px !important;");
                    mailMessage.AppendLine("                margin: 20px 0 !important;");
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
                    mailMessage.AppendLine("            .warning {");
                    mailMessage.AppendLine("                background-color: #fef3c7 !important;");
                    mailMessage.AppendLine("                border-left: 4px solid #f59e0b !important;");
                    mailMessage.AppendLine("                padding: 15px !important;");
                    mailMessage.AppendLine("                margin: 20px 0 !important;");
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
                    mailMessage.AppendLine("                        <tr style=\"background-color: #341f97; font-weight: 700; box-sizing: border-box; border-color: inherit; border-style: solid; border-width: 0\">");
                    mailMessage.AppendLine("                            <td class=\"text-center pb-4\"");
                    mailMessage.AppendLine("                                style=\"box-sizing:border-box;border-color:inherit;border-style:solid;border-width:0;padding-bottom:1.5rem!important;text-align:center!important\">");
                    mailMessage.AppendLine($"                                <p class=\"email-title\"");
                    mailMessage.AppendLine("                                   style=\"box-sizing:border-box;margin-top:20px;margin-bottom:10px;font-size:22px;color:#fff;padding-top:12px;text-align:center!important\">");
                    mailMessage.AppendLine($"                                    NEXT LEVEL");
                    mailMessage.AppendLine("                                </p>");
                    mailMessage.AppendLine("                            </td>");
                    mailMessage.AppendLine("                        </tr>");
                    mailMessage.AppendLine("                    </table>");
                    mailMessage.AppendLine("                </div>");
                    mailMessage.AppendLine("                <div class=\"content\" style=\"box-sizing: border-box; display: block; Margin: 0 auto; max-width: 580px;\">");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                    <!-- START CENTERED WHITE CONTAINER -->");
                    mailMessage.AppendLine("                    <table role=\"presentation\" class=\"main\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; background: #ffffff; border-radius: 3px; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                        <!-- START MAIN CONTENT AREA -->");
                    mailMessage.AppendLine("                        <tr>");
                    mailMessage.AppendLine("                            <td class=\"wrapper\" style=\"font-family: sans-serif; font-size: 14px; vertical-align: top; box-sizing: border-box; padding: 20px;\" valign=\"top\">");
                    mailMessage.AppendLine("                                <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                                    <tr>");
                    mailMessage.AppendLine("                                        <td style=\"font-family: sans-serif; font-size: 14px; vertical-align: top;\" valign=\"top\">");
                    mailMessage.AppendLine($"                                            <h2>Your NEXT LEVEL Subscription Expires in {args.Days}</h2>");
                    mailMessage.AppendLine($"                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">Hi {userInfo.FullName},</p>");
                    mailMessage.AppendLine($"                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">");
                    mailMessage.AppendLine($"                                                {tanentexpiryitle}");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine($"                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">");
                    mailMessage.AppendLine($"                                                Our records indicate that your current subscription");
                    mailMessage.AppendLine($"                                                plan is set to expire on <b>{args.Tenants.SubscriptionEndDateUtc.Value.Date.ToString("dd/MM/yyyy")}</b>. This is in less than {args.Days}.");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("                                            <p style=\"font-family: sans-serif; font-size: 14px; font-weight: normal; margin: 0; margin-bottom: 15px;\">");
                    mailMessage.AppendLine("                                                To ensure uninterrupted access to all NEXT LEVEL");
                    mailMessage.AppendLine("                                                features and services, we recommend renewing your");
                    mailMessage.AppendLine("                                                subscription at your earliest convenience.");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("                                            <div class=\"warning\">");
                    mailMessage.AppendLine("                                                <h3>What happens if you don't renew?</h3>");
                    mailMessage.AppendLine("                                                <p>If your subscription is not renewed by the expiration date, your account will be automatically suspended. This means you and your team will immediately lose access to the NEXT LEVEL application and all associated data.</p>");
                    mailMessage.AppendLine("                                            </div>");
                    mailMessage.AppendLine("                                            ");
                    mailMessage.AppendLine("                                            <center>");
                    mailMessage.AppendLine("                                                <a href=\"https://mynextlevel.online\" target=\"_blank\" style=\"border: solid 1px #ec0867; border-radius: 5px; box-sizing: border-box; cursor: pointer; display: inline-block; font-size: 14px; font-weight: bold; margin: 0; padding: 12px 25px; text-decoration: none; text-transform: capitalize; background-color: #341f97; border-color: #341f97; color: #ffffff;\">RENEW YOUR SUBSCRIPTION</a>");
                    mailMessage.AppendLine("                                            </center>");
                    mailMessage.AppendLine("                                            <h3>Need help or have questions?</h3>");
                    mailMessage.AppendLine("                                            <p>If you have any questions about your plan, billing, or need assistance, please contact our support team directly at <a href=\"mailto:nextlevel@thinkprox.com\">nextlevel@thinkprox.com</a> or call at +966 54 131 5681 / +973 3899 0304.</p>");
                    mailMessage.AppendLine("                                            <p>We are here to ensure your continued success with NEXT LEVEL.</p>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                                            <p>Thank you for your prompt attention to this matter.</p>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                                            <p>");
                    mailMessage.AppendLine("                                                Sincerely,<br>");
                    mailMessage.AppendLine("                                                The NEXT LEVEL Team<br>");
                    mailMessage.AppendLine("                                                Think Prox");
                    mailMessage.AppendLine("                                            </p>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                                        </td>");
                    mailMessage.AppendLine("                                    </tr>");
                    mailMessage.AppendLine("                                </table>");
                    mailMessage.AppendLine("                            </td>");
                    mailMessage.AppendLine("                        </tr>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("                        <!-- END MAIN CONTENT AREA -->");
                    mailMessage.AppendLine("                    </table>");
                    mailMessage.AppendLine("");
                    mailMessage.AppendLine("    <!-- START FOOTER -->");
                    mailMessage.AppendLine("                    <div class=\"footer\" style=\"clear: both; Margin-top: 10px; text-align: center; width: 100%;\">");
                    mailMessage.AppendLine("                        <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt; min-width: 100%; width: 100%;\" width=\"100%\">");
                    mailMessage.AppendLine("                          ");
                    mailMessage.AppendLine("                            <tr>");
                    mailMessage.AppendLine("                                <td class=\"content-block powered-by\" style=\"font-family: sans-serif; vertical-align: top; padding-bottom: 10px; padding-top: 10px; color: #9a9ea6; font-size: 12px; text-align: center;\" valign=\"top\" align=\"center\">");
                    mailMessage.AppendLine("                                    <p>This is an automated message. Please do not reply to this email, as this inbox is not monitored.</p>");
                    mailMessage.AppendLine($"                                    <p>© {DateTime.Now.Year.ToString()} Think Prox. All rights reserved.</p>");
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
                    MailMessage mail = new MailMessage
                    {
                        Subject = "NEXT LEVEL",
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



