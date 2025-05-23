using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.ObjectMapping;
using Abp.UI;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Importing;
using GRC.CAR.Dtos;
using GRC.HSE;
using GRC.Notifications;
using GRC.Storage;
using Microsoft.AspNetCore.Identity;

namespace GRC.CAR.CorrectiveActionNotification
{
    public class CANotificationJob : AsyncBackgroundJob<CANotificationJobArgs>, ITransientDependency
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

        public CANotificationJob(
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

        protected override async Task ExecuteAsync(CANotificationJobArgs args)
        {
            await SendEmailNotification(args); // properly awaited
        }

        private async Task SendEmailNotification(CANotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        await SendNotificationAsync(args); // properly awaited
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Notification failed", ex);
                    }
                }

                await uow.CompleteAsync(); // only called after all awaits complete
            }
        }

        private async Task SendNotificationAsync(CANotificationJobArgs args)
        {
            
            if(args.Status.Value==10)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.Corrective.CreatorUserId.Value);
                await _appNotifier.SendMessageAsync(
                receiver.ToUserIdentifier(),
                $"The Corrective Action '{args.Corrective.AutoCode}' you submitted has been rejected by the {sender.FullName}",NotificationSeverity.Info );

                var rejectedMessage = $"Corrective Action (CA '{args.Corrective.AutoCode}') you submitted has been rejected by the reviewer";
                //  Email preparation
                var mailMessageRejection = new StringBuilder();

                mailMessageRejection = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageRejection.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REJECTED – CA" + args.Corrective.AutoCode );
                mailMessageRejection.Replace("{FullName}", receiver.FullName);
                mailMessageRejection.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageRejection.Replace("{Task_Title}", rejectedMessage);
                mailMessageRejection.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailRejection = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REJECTED – CA" + args.Corrective.AutoCode,
                    Body = mailMessageRejection.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailRejection);
            }
            else if(args.Status.Value == 2)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.Corrective.CreatorUserId.Value);
                await _appNotifier.SendMessageAsync(
                receiver.ToUserIdentifier(),
                $"The Corrective Action '{args.Corrective.AutoCode}' you submitted has been rejected by the {sender.FullName}", NotificationSeverity.Info);

                var reviewedAndReasignedMessage = $"Corrective Action (CA '{args.Corrective.AutoCode}') has been reassigned to you for your review, analysis, and further action";
                //  Email preparation
                var mailMessageReviewedAndReasigned = new StringBuilder();

                mailMessageReviewedAndReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReviewedAndReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REASSIGNED – CA" + args.Corrective.AutoCode);
                mailMessageReviewedAndReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReviewedAndReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReviewedAndReasigned.Replace("{Task_Title}", reviewedAndReasignedMessage);
                mailMessageReviewedAndReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailReviewedAndReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REASSIGNED – CA" + args.Corrective.AutoCode,
                    Body = mailMessageReviewedAndReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReviewedAndReasigned);
            }
            else if (args.Status.Value == 3)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), "You have been assigned the role of administrator for a corrective action", NotificationSeverity.Info);

                var ReasignedMessage = $"Corrective Action (CA '{args.Corrective.AutoCode}') has been reassigned to you for your review, analysis, and further action";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REASSIGNED – CA " + args.Corrective.AutoCode);
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Task_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REASSIGNED – CA" + args.Corrective.AutoCode,
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.Corrective.CreatorUserId.Value);
                // In-app notification
                await _appNotifier.SendMessageAsync(
                    receiver.ToUserIdentifier(),
                    $"A New Corrective Action '{args.Corrective.AutoCode}' has been assigned to you by {sender.FullName}",
                    NotificationSeverity.Info
                );

                //  Email preparation
                var mailMessage = new StringBuilder();

                mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessage.Replace("{EMAIL_TITLE}", "NEW CORRECTIVE ACTION");
                mailMessage.Replace("{FullName}", receiver.FullName);
                mailMessage.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessage.Replace("{Task_Title}", args.Corrective.CorrectiveDescription);
                mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mail = new MailMessage
                {
                    Subject = "NEW CORRECTIVE ACTION",
                    Body = mailMessage.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mail);
            }
           
        }

    }

}




