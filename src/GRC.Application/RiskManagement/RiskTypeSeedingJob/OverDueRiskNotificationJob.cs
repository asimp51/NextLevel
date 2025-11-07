using Abp;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Configuration;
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
using GRC.RiskManagement.Dtos;
using GRC.Storage;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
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
using System.Threading;
using System.Threading.Tasks;

namespace GRC.InternalAudit
{
    public class OverDueRiskNotificationJob : AsyncBackgroundJob<OverDueRiskNotificationJobArgs>, ITransientDependency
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
        private readonly ILocalizationManager _localizationManager;
        private readonly ISettingManager _settingManager;
        public UserManager UserManager { get; set; }

        public OverDueRiskNotificationJob(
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
            ISettingManager settingManager)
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
            _settingManager = settingManager;
        }

        protected override async Task ExecuteAsync(OverDueRiskNotificationJobArgs args)
        {
           
            SendEmailNotification(args);
        }

        private async void SendEmailNotification(OverDueRiskNotificationJobArgs args)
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

        private async Task SendNotificationAsync(OverDueRiskNotificationJobArgs args)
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
                    var user = await UserManager.GetUserByIdAsync(args.UserId.Value);
                    var culture = (user?.TenantId == 12) ? "ar" : "en";
                    CultureInfo.CurrentUICulture = new CultureInfo(culture);
                    CultureInfo.CurrentCulture = new CultureInfo(culture);
                    //var culture = user?. ?? "en";


                    DateTime dueDate = (DateTime)args.Risk.NextRiskDate;
                    DateTime currentDate = DateTime.Now;
                    TimeSpan difference = dueDate - currentDate;
                    int daysRemaining = Math.Abs(difference.Days);
                    string riskTitle;
                  //  riskTitle = $"The risk titled <b>\"{args.Risk.Title}\"</b> that \"{senderUser.FullName}\" assigned to you is now overdue by \"{args.DaysBeforeDue} day\". Note that this was a \"{(args.RiskType)}\" risk with a due date of \"{args.Risk.NextRiskDate?.ToString("dd/MM/yyyy")}\". Please report any issue or questions to the risk assignor. ";
                    var message = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("riskDueDateNotification");
                    riskTitle = string.Format(message,
                              args.Risk.Title,
                              senderUser.FullName,
                              daysRemaining,
                              args.RiskType,
                              args.Risk.NextRiskDate?.ToString("dd/MM/yyyy")
                     );
                    
                    var emailTitle = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("RiskNotification");
                    var riskdetail = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Riskdetail");
                    var pastlink = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("PastLink");
                    var or = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Or");
                    var clickhere = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("ClickHere");
                    var hi = _localizationManager.GetSource(GRCConsts.LocalizationSourceName).GetString("Hi");


                    var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={(int?)args.Risk.TenantId}&UserId={args.UserId.Value}";

                    var mailMessage = new StringBuilder();

                    mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                    mailMessage.Replace("{EMAIL_TITLE}", emailTitle);
                    mailMessage.Replace("{FullName}", userInfo.FullName);
                    mailMessage.Replace("{Priority}", (args.RiskType));
                    mailMessage.Replace("{Sender}", senderUser.FullName);
                    mailMessage.Replace("{Date}", args.Risk.NextRiskDate?.ToString("dd/MM/yyyy"));
                    mailMessage.Replace("{Risk_Title}", riskTitle);
                    mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);
                    mailMessage.Replace("{Risk_Details}", riskdetail);
                    mailMessage.Replace("{Past_Link}", pastlink);
                    mailMessage.Replace("{Or}", or);
                    mailMessage.Replace("{Click_Here}", clickhere);
                    mailMessage.Replace("{Hi}", hi);

                    mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                    string bodyHtml = mailMessage.ToString();
                    if (culture == "ar")
                    {
                        // Add RTL direction and alignment to HTML and BODY tags
                        bodyHtml = bodyHtml
                            .Replace("<html", "<html dir='rtl' lang='ar'")
                            .Replace("<body", "<body style='direction:rtl; text-align:right; font-family:\"Segoe UI\", Tahoma, Geneva, Verdana, sans-serif;'");
                        bodyHtml = bodyHtml.Replace("align=\"left\"", "align=\"right\" dir=\"rtl\"");

                        // Optional: adjust greeting
                        bodyHtml = bodyHtml.Replace("Hi {FullName},", "مرحباً {FullName},");
                    }
                    else
                    {
                        // Ensure LTR remains consistent for non-Arabic
                        bodyHtml = bodyHtml
                            .Replace("<html", "<html dir='ltr' lang='en'")
                            .Replace("<body", "<body style='direction:ltr; text-align:left; font-family:\"Segoe UI\", Tahoma, Geneva, Verdana, sans-serif;'");
                    }
                    MailMessage mail = new MailMessage
                    {
                        Subject = emailTitle,
                        Body = bodyHtml,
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



