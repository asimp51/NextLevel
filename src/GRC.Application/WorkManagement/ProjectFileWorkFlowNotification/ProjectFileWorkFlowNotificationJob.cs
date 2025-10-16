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
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Inspection.Dtos;
using GRC.InternalAudit.Dtos;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.Storage;
using GRC.WorkManagement.Dtos;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using PayPalCheckoutSdk.Orders;
using Stripe;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static UglyToad.PdfPig.Core.PdfSubpath;

namespace GRC.WorkManagement.ProjectFileWorkFlowNotification
{
    public class ProjectFileWorkFlowNotificationJob : AsyncBackgroundJob<ProjectFileWorkflowNotificationJobArgs>, ITransientDependency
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

        public ProjectFileWorkFlowNotificationJob(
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

        protected override async Task ExecuteAsync(ProjectFileWorkflowNotificationJobArgs args)
        {
           
            SendEmailNotification(args);
        }

        private async void SendEmailNotification(ProjectFileWorkflowNotificationJobArgs args)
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

        private async Task SendNotificationAsync(ProjectFileWorkflowNotificationJobArgs args)
        {

            //   await UserManager.InitializeOptionsAsync(tenantId);
                User usermain = new User();
               
                using (var uow = _unitOfWorkManager.Begin())
                {
                using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
                {

                    //  usermain = await UserManager.GetUserByIdAsync(args.SenderId.Value);

                    string senderemail = "noreply@mynextlevel.online";

                    //var userInfo = _lookup_userRepository.FirstOrDefault(x=>x.Id== args.UserId.Value);
                    var senderUser = await _lookup_userRepository.FirstOrDefaultAsync(args.SenderId.Value);
                    var userInfo = await _lookup_userRepository.FirstOrDefaultAsync(args.UserId.Value);
                   
                    DateTime dueDate = (DateTime)args.ProjectFileWorkFlow.CreationTime;
                    // Get current date
                    DateTime currentDate = DateTime.Now;
                    
                    // Calculate the difference
                    TimeSpan difference = dueDate - currentDate;
                    int daysRemaining = Math.Abs(difference.Days);
                    string documentTitle;
                    string dff;
                      documentTitle = $"The document <b>\"{args.ProjectFileWorkFlow.FileName}\"</b>  is now awaiting your review and approval. As this Document Management is significantly overdue by {daysRemaining} days from the Creation date of \"{args.ProjectFileWorkFlow.CreationTime.Date.ToString("dd/MM/yyyy")}\", your immediate action is requested to move this process forward.";
                   // documentTitle = $"The document <b>\"{args.ProjectFileWorkFlow.FileName}\"</b> has been assigned to you by {senderUser.FullName} for review and approval.Please open the following link, review the document, and provide your feedback.";


                    var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.ProjectFileWorkFlow.TenantId}&UserId={args.UserId.Value}";
                    var mailMessage = new StringBuilder();

                    mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.ProjectFileWorkFlow.TenantId);
                  
                    mailMessage.Replace("{EMAIL_TITLE}", "DOCUMENT MANAGEMENT NOTIFICATION");
                    mailMessage.Replace("{FullName}", userInfo.FullName);
                    mailMessage.Replace("{Priority}", args.ProjectFileWorkFlow.Status == 1 ? "New" : args.ProjectFileWorkFlow.Status == 2 ? "In Planning" : args.ProjectFileWorkFlow.Status == 3 ? "Audit Plan Notified" : args.ProjectFileWorkFlow.Status == 4 ? "Cancelled" : args.ProjectFileWorkFlow.Status == 5 ? "In Progress" : args.ProjectFileWorkFlow.Status == 6 ? "Completed" : "UnApproved");
                    mailMessage.Replace("{Sender}", senderUser.FullName);
                    mailMessage.Replace("{Date}", args.ProjectFileWorkFlow.CreationTime.Date.ToString("dd/MM/yyyy"));
                    mailMessage.Replace("{Document_Title}", documentTitle);
                    mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);

                    mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                    MailMessage mail = new MailMessage
                    {
                        Subject = "DOCUMENT MANAGEMENT NOTIFICATION",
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




