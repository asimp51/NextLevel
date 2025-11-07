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

                    var mailMessage = new StringBuilder();
                    
                    mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, (int?)args.InternalAuditSchedule.TenantId);
                  
                    mailMessage.Replace("{EMAIL_TITLE}", emailtitle);
                    mailMessage.Replace("{FullName}", userInfo.FullName);
                    mailMessage.Replace("{Priority}", (args.InternalAuditSchedule.Status == 1 ? "New" : args.InternalAuditSchedule.Status == 2 ? "In Planning" : args.InternalAuditSchedule.Status == 3 ? "Audit Plan Notified" : args.InternalAuditSchedule.Status == 4 ? "Cancelled" : args.InternalAuditSchedule.Status == 5 ? "In Progress" : args.InternalAuditSchedule.Status == 6 ? "Completed" : " "));
                    mailMessage.Replace("{Sender}", senderUser.FullName);
                    mailMessage.Replace("{Date}", args.InternalAuditSchedule.Date.ToString("dd/MM/yyyy"));
                    mailMessage.Replace("{Audit_Title}", auditTitle);
                    mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);
                    mailMessage.Replace("{Audit_Login}", auditlogin);
                    

                    mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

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





