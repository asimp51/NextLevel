using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Localization;
using Abp.Localization.Sources;
using Abp.ObjectMapping;
using Abp.Threading;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using GRC.Authorization.Roles;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Notifications;
using GRC.Storage;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Runtime.Session;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Ical.Net;
using System.IO;
using System.Net.Mail;
using System.Text;
using GRC.MRM.Dtos;
using Abp;
using PayPalCheckoutSdk.Orders;
using System.Net.Sockets;
using System.Globalization;
using Microsoft.VisualBasic;

namespace GRC.Authorization.Users.Importing
{
    public class DocumentNotificationJob : AsyncBackgroundJob<TaskNotificationJobArgs>, ITransientDependency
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
        public UserManager UserManager { get; set; }

        public DocumentNotificationJob(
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
            IUnitOfWorkManager unitOfWorkManager)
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
        }

        protected override async Task ExecuteAsync(TaskNotificationJobArgs args)
        {
           // var users = GetUserListFromExcelOrNull(args);
           
            SendEmailNotification(args);
        }

        //private List<ImportUserDto> GetUserListFromExcelOrNull(ImportUsersFromExcelJobArgs args)
        //{
        //    using (var uow = _unitOfWorkManager.Begin())
        //    {
        //        using (CurrentUnitOfWork.SetTenantId(args.TenantId))
        //        {
        //            try
        //            {
        //                var file = AsyncHelper.RunSync(() => _binaryObjectManager.GetOrNullAsync(args.BinaryObjectId));
        //                return _userListExcelDataReader.GetUsersFromExcel(file.Bytes);
        //            }
        //            catch (Exception)
        //            {
        //                return null;
        //            }
        //            finally
        //            {
        //                uow.Complete();
        //            }
        //        }
        //    }
        //}

        private async void SendEmailNotification(TaskNotificationJobArgs args)
        {
           

                using (var uow = _unitOfWorkManager.Begin())
                {
                    using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                    {

                        try
                        {
                        await SendNotificationAsync(args);
                        }
                        catch (UserFriendlyException exception)
                        {
                            // user.Exception = exception.Message;
                            //   invalidUsers.Add(user);
                        }
                        catch (Exception exception)
                        {
                            //  user.Exception = exception.ToString();
                            //  invalidUsers.Add(user);
                        }

                    }
                    uow.Complete();

                }

            

         
        }

        private async Task SendNotificationAsync(TaskNotificationJobArgs args)
        {
            //   var tenantId = CurrentUnitOfWork.GetTenantId();

            //   await UserManager.InitializeOptionsAsync(tenantId);
             GRC.Authorization.Users.User usermain =new User();
            List<Attendee> Attendees = new List<Attendee>();
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                   
                        usermain = await UserManager.GetUserByIdAsync(args.SenderId.Value);

                    var userInfo = await UserManager.GetUserByIdAsync(args.UserId.Value);
                    if(args.NotificationType==2)
                    await _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), (args.Approval!=null ? args.Approval.DocumentName : args.WorkFlowApproval.FileName) + " need your approval", NotificationSeverity.Info);
                    else if(args.NotificationType ==3)
                        await _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), (args.Approval != null ? args.Approval.DocumentName : args.WorkFlowApproval.FileName) + " is Approved", NotificationSeverity.Info);
                    else await _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), (args.Approval != null ? args.Approval.DocumentName : args.WorkFlowApproval.FileName) + " is Rejected", NotificationSeverity.Info);

                    var mailMessage = new StringBuilder();
                  
                    mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                    mailMessage.Replace("{EMAIL_TITLE}", "DOCUMENT NOTIFICATION");
                    mailMessage.Replace("{FullName}", userInfo.FullName);
                    mailMessage.Replace("{Sender}", usermain.FullName);
                    mailMessage.Replace("{DocumentName}", (args.Approval != null ? args.Approval.DocumentName : args.WorkFlowApproval.FileName));
                    mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                    MailMessage mail = new MailMessage
                            {
                                Subject = "NEW NOTIFICATION",
                                Body = mailMessage.ToString(),
                                IsBodyHtml = true,
                                To = { userInfo.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };


                    await _emailSender.SendAsync(mail);
                        
                    
                }
                uow.Complete();

            }
        }
        private async Task ProcessImportUsersResultAsync(ImportUsersFromExcelJobArgs args, List<ImportUserDto> invalidUsers)
        {
            if (invalidUsers.Any())
            {
                var file = _invalidUserExporter.ExportToFile(invalidUsers);
                await _appNotifier.SomeUsersCouldntBeImported(args.User, file.FileToken, file.FileType, file.FileName);
            }
            else
            {
                await _appNotifier.SendMessageAsync(
                    args.User,
                    new LocalizableString("AllUsersSuccessfullyImportedFromExcel", GRCConsts.LocalizationSourceName),
                    null,
                    Abp.Notifications.NotificationSeverity.Success);
            }
        }

        private void SendInvalidExcelNotification(ImportUsersFromExcelJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(
                        args.User,
                        new LocalizableString("FileCantBeConvertedToUserList", GRCConsts.LocalizationSourceName),
                        null,
                        Abp.Notifications.NotificationSeverity.Warn));
                }
                uow.Complete();
            }
        }

        private string GetRoleNameFromDisplayName(string displayName, List<Role> roleList)
        {
            return roleList.FirstOrDefault(
                r => r.DisplayName?.ToLowerInvariant() == displayName?.ToLowerInvariant()
            )?.Name;
        }
    }


}
