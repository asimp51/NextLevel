using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.ObjectMapping;
using Abp.UI;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Importing;
using GRC.CAR.Dtos;
using GRC.Common;
using GRC.HSE;
using GRC.Notifications;
using GRC.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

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
                //await _appNotifier.SendMessageAsync(
                //receiver.ToUserIdentifier(),
                //$"The Corrective Action {args.Corrective.AutoCode} you submitted has been rejected by the {sender.FullName} .", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                  receiver.ToUserIdentifier(),
                  new LocalizableString("TheCorrectiveAction{0}yousubmittedhasbeenrejectedbythe{1}", GRCConsts.LocalizationSourceName),
                  new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", sender.FullName } },
                  Abp.Notifications.NotificationSeverity.Success);
                var rejectedMessage = $"Corrective Action ({args.Corrective.AutoCode}) you submitted has been rejected by the reviewer.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.Corrective.CreatorUserId.Value}";

                var mailMessageRejection = new StringBuilder();

                mailMessageRejection = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageRejection.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REJECTED – " + args.Corrective.AutoCode );
                mailMessageRejection.Replace("{FullName}", receiver.FullName);
                mailMessageRejection.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageRejection.Replace("{Corrective_Title}", rejectedMessage);
                mailMessageRejection.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageRejection.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailRejection = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REJECTED – " + args.Corrective.AutoCode,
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
                //await _appNotifier.SendMessageAsync(
                //receiver.ToUserIdentifier(),
                //$"The Corrective Action {args.Corrective.AutoCode} you submitted has been reassigned by the {sender.FullName} .", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                  receiver.ToUserIdentifier(),
                  new LocalizableString("TheCorrectiveAction{0}yousubmittedhasbeenreassignedbythe{1}", GRCConsts.LocalizationSourceName),
                  new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", sender.FullName } },
                  Abp.Notifications.NotificationSeverity.Success);
                var reviewedAndReasignedMessage = $"Corrective Action ({args.Corrective.AutoCode}) has been reassigned to you for your review, analysis, and further action.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.Corrective.CreatorUserId.Value}";

                var mailMessageReviewedAndReasigned = new StringBuilder();

                mailMessageReviewedAndReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReviewedAndReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REASSIGNED –" + args.Corrective.AutoCode);
                mailMessageReviewedAndReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReviewedAndReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReviewedAndReasigned.Replace("{Corrective_Title}", reviewedAndReasignedMessage);
                mailMessageReviewedAndReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReviewedAndReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReviewedAndReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REASSIGNED –" + args.Corrective.AutoCode,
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
                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned the role of administrator for a corrective action.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                 receiver.ToUserIdentifier(),
                 new LocalizableString("Youhavebeenassignedtheroleofadministratorforacorrectiveaction", GRCConsts.LocalizationSourceName),
                 null,
                 Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"Corrective Action ({args.Corrective.AutoCode}) has been reassigned to you for your review, analysis, and further action.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION REASSIGNED – " + args.Corrective.AutoCode);
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION REASSIGNED –" + args.Corrective.AutoCode,
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 4)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);

                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to take containment / correction actions for Corrective Action ID {args.Corrective.AutoCode} You have until  {args.Corrective.CorrectionDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                  receiver.ToUserIdentifier(),
                  new LocalizableString("TakeContainmentCorrectiveAction{0}youhaveuntillComplete{1}reportAnyIssue", GRCConsts.LocalizationSourceName),
                  new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.CorrectionDueDate?.ToString("MM/dd/yyyy") ?? " " } },
                  Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"You have been assigned to take containment / correction actions for Corrective Action ID ({args.Corrective.AutoCode}) You have until  {args.Corrective.CorrectionDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();
                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED" + args.Corrective.AutoCode + "FOR CORRECTION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED" + args.Corrective.AutoCode + "FOR CORRECTION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            } 
             else if (args.Status.Value == 5)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                args.Corrective.CorrectionVerificationDueDate = (args.Corrective.CorrectionVerificationFrequency == 1 ? args.Corrective.CorrectionActionTakekByLastModifiedTime.Value.AddDays(args.Corrective.CorrectionVerificationDuration.Value) : args.Corrective.CorrectionVerificationFrequency == 2 ? args.Corrective.CorrectionActionTakekByLastModifiedTime.Value.AddDays(7 * args.Corrective.CorrectionVerificationDuration.Value) : args.Corrective.CorrectionActionTakekByLastModifiedTime.Value.AddMonths(args.Corrective.CorrectionVerificationDuration.Value));

                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to review and verify the containment / correction actions for Corrective Action ID {args.Corrective.AutoCode} You have until  {args.Corrective.CorrectionVerificationDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                 receiver.ToUserIdentifier(),
                 new LocalizableString("YouhavebeenassignedtoreviewandverifythecontainmentcorrectionactionsforCorrectiveActionID{0}Youhaveuntil{1}tocompleteit.Pleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
                 new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.CorrectionVerificationDueDate?.ToString("MM/dd/yyyy") ?? " " } },
                 Abp.Notifications.NotificationSeverity.Success);
                var ContainmentVerificationMessage = $"You have been assigned to review and verify the containment/ correction for Corrective Action ID ({args.Corrective.AutoCode}) You have until  {args.Corrective.CorrectionVerificationDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR VERIFICATION OF CORRECTION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ContainmentVerificationMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR VERIFICATION OF CORRECTION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 6)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"Investigate and determine the root cause for Corrective Action ID {args.Corrective.AutoCode}. You have until  {args.Corrective.InvestigationDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
               receiver.ToUserIdentifier(),
               new LocalizableString("InvestigateanddeterminetherootcauseforCorrectiveActionID{0}.Youhaveuntil{1}tocompleteit.Pleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
               new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.InvestigationDueDate?.ToString("MM/dd/yyyy") ?? " " } },
               Abp.Notifications.NotificationSeverity.Success);

                var ReasignedMessage = $"Investigate and determine the root cause for Corrective Action ID ({args.Corrective.AutoCode}). You have until  {args.Corrective.InvestigationDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR INVESTIGATION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR INVESTIGATION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 7)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                args.Corrective.ReviewAndApproveDate = (args.Corrective.ReviewApprovalFrequency == 1 ? args.Corrective.RCALastModifeidDate.Value.AddDays(args.Corrective.ReviewApprovalDuration.Value) : args.Corrective.CorrectiveFrequency == 2 ? args.Corrective.RCALastModifeidDate.Value.AddDays(7 * args.Corrective.ReviewApprovalDuration.Value) : args.Corrective.RCALastModifeidDate.Value.AddMonths(args.Corrective.ReviewApprovalDuration.Value));

                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to review and approve the proposed corrective actions for Corrective Action ID  {args.Corrective.AutoCode}. You have until  {args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
              receiver.ToUserIdentifier(),
              new LocalizableString("YouhavebeenassignedtoreviewandapprovetheproposedcorrectiveactionsforCorrectiveActionID{0}.Youhaveuntil{1}tocompleteit.Pleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
              new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " " } },
              Abp.Notifications.NotificationSeverity.Success);

                var ReasignedMessage = $"You have been assigned to review and approve the proposed corrective actions for Corrective Action ID  ({args.Corrective.AutoCode}). You have until  {args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR APPROVAL OF PROPOSED ACTIONS");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR APPROVAL OF PROPOSED ACTIONS",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 8)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);              
                args.Corrective.ReviewAndApproveDate = (args.Corrective.ReviewApprovalFrequency == 1 ? args.Corrective.RCALastModifeidDate.Value.AddDays(args.Corrective.ReviewApprovalDuration.Value) : args.Corrective.CorrectiveFrequency == 2 ? args.Corrective.RCALastModifeidDate.Value.AddDays(7 * args.Corrective.ReviewApprovalDuration.Value) : args.Corrective.RCALastModifeidDate.Value.AddMonths(args.Corrective.ReviewApprovalDuration.Value));

                //await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to review and approve the proposed corrective actions for Corrective Action ID  {args.Corrective.AutoCode}. You have until  {args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
              receiver.ToUserIdentifier(),
              new LocalizableString("YouhavebeenassignedtoreviewandapprovetheproposedcorrectiveactionsforCorrectiveActionID{0}.Youhaveuntil{1}tocompleteit.Pleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
              new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " " } },
              Abp.Notifications.NotificationSeverity.Success);

                var ReasignedMessage = $"You have been assigned to review and approve the proposed corrective actions for Corrective Action ID  ({args.Corrective.AutoCode}). You have until  {args.Corrective.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR APPROVAL OF PROPOSED ACTIONS");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR APPROVAL OF PROPOSED ACTIONS",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 9)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                args.Corrective.CorrectiveDate = (args.Corrective.CorrectiveFrequency == 1 ? args.Corrective.ReviewAndApprovedLastModifiedTime.Value.AddDays(args.Corrective.CorrectiveDuration.Value) : args.Corrective.CorrectiveFrequency == 2 ? args.Corrective.ReviewAndApprovedLastModifiedTime.Value.AddDays(7 * args.Corrective.CorrectiveDuration.Value) : args.Corrective.ReviewAndApprovedLastModifiedTime.Value.AddMonths(args.Corrective.CorrectiveDuration.Value));

               // await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to implement the approved corrective actions related to Corrective Action ID {args.Corrective.AutoCode}. You have until  {args.Corrective.CorrectiveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
             receiver.ToUserIdentifier(),
             new LocalizableString("YouhavebeenassignedtoimplementtheapprovedcorrectiveactionsrelatedtoCorrectiveActionID{0}.Youhaveuntil{1}tocompleteit.Pleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
             new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.CorrectiveDate?.ToString("MM/dd/yyyy") ?? " " } },
             Abp.Notifications.NotificationSeverity.Success);
                var implementationMessage = $"You have been assigned to implement the approved corrective actions related to Corrective Action ID ({args.Corrective.AutoCode}). You have until  {args.Corrective.CorrectiveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR IMPLEMENTATION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", implementationMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + "FOR IMPLEMENTATION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 11)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                args.Corrective.ReviewAndVerificationDate = (args.Corrective.ReviewVerificationFrequency == 1 ? args.Corrective.ImplementationModifiedDate.Value.AddDays(args.Corrective.ReviewVerificationDuration.Value) : args.Corrective.ReviewVerificationFrequency == 2 ? args.Corrective.ImplementationModifiedDate.Value.AddDays(7 * args.Corrective.ReviewVerificationDuration.Value) : args.Corrective.ImplementationModifiedDate.Value.AddMonths(args.Corrective.ReviewVerificationDuration.Value));
                
            //    await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been assigned to review and verify the effectiveness of Corrective Action ID {args.Corrective.AutoCode}.Confirm completion in the system. You have until  {args.Corrective.ReviewAndVerificationDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
             receiver.ToUserIdentifier(),
             new LocalizableString("YouhavebeenassignedtoreviewandverifytheeffectivenessofCorrectiveActionID{0}ConfirmcompletioninthesystemYouhaveuntil{1}tocompleteitPleasereportanyissuesorquestionstothetaskassignor", GRCConsts.LocalizationSourceName),
             new Dictionary<string, object> { { "0", args.Corrective.AutoCode }, { "1", args.Corrective.ReviewAndVerificationDate?.ToString("MM/dd/yyyy") ?? " " } },
             Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"You have been assigned to review and verify the effectiveness of Corrective Action ID ({args.Corrective.AutoCode}). You have until  {args.Corrective.ReviewAndVerificationDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + ") FOR VERIFICATION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + args.Corrective.AutoCode + ") FOR VERIFICATION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 39)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
               // await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"The target date for Corrective Action ID ({args.Corrective.AutoCode}) is in 3 days.Please ensure timely completion to avoid delays or request an extension if needed.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
            receiver.ToUserIdentifier(),
            new LocalizableString("ThetargetdateforCorrectiveActionID{0}isin3daysPleaseensuretimelycompletiontoavoiddelaysorrequestanextensionifneeded", GRCConsts.LocalizationSourceName),
            new Dictionary<string, object> { { "0", args.Corrective.AutoCode } },
            Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"The target date for Corrective Action ID ({args.Corrective.AutoCode}) is in 3 days. Please ensure timely completion to avoid delays or request an extension if needed.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION NEARING DEADLINE " + args.Corrective.AutoCode );
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION NEARING DEADLINE "+ args.Corrective.AutoCode,
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 40)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
              //  await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"Today is the target date for Corrective Action ID ({args.Corrective.AutoCode}).Please prioritize this task to ensure timely completion or request an extension if needed.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                             receiver.ToUserIdentifier(),
                             new LocalizableString("TodayisthetargetdateforCorrectiveActionID({0})Pleaseprioritizethistasktoensuretimelycompletionorrequestanextensionifneeded", GRCConsts.LocalizationSourceName),
                             new Dictionary<string, object> { { "0", args.Corrective.AutoCode } },
                             Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"Today is the target date for Corrective Action ID ('{args.Corrective.AutoCode}').Please prioritize this task to ensure timely completion or request an extension if needed.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION " + args.Corrective.AutoCode + "DUE TODAY"); 
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {
                    
                    Subject = "CORRECTIVE ACTION " + args.Corrective.AutoCode + "DUE TODAY",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 41)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
              //  await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"Corrective Action ID ({args.Corrective.AutoCode}) is past its due date. Immediate action is required. Update the status or request an extension if needed.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                         receiver.ToUserIdentifier(),
                         new LocalizableString("CorrectiveActionID({0})ispastitsduedateImmediateactionisrequiredUpdatethestatusorrequestanextensionifneeded", GRCConsts.LocalizationSourceName),
                         new Dictionary<string, object> { { "0", args.Corrective.AutoCode } },
                         Abp.Notifications.NotificationSeverity.Success);

                var ReasignedMessage = $"Corrective Action ID ({args.Corrective.AutoCode}) is past its due date. Immediate action is required. Update the status or request an extension if needed.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "URGENT: CORRECTIVE ACTION OVERDUE" + args.Corrective.AutoCode);
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {

                    Subject = "URGENT: CORRECTIVE ACTION OVERDUE" + args.Corrective.AutoCode,
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 42)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
              //  await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"You have been tagged in a communication related to Corrective Action ({args.Corrective.AutoCode}).", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                        receiver.ToUserIdentifier(),
                        new LocalizableString("YouhavebeentaggedinacommunicationrelatedtoCorrectiveAction({0})", GRCConsts.LocalizationSourceName),
                        new Dictionary<string, object> { { "0", args.Corrective.AutoCode } },
                        Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"You have been tagged in a communication related to Corrective Action ({args.Corrective.AutoCode}).";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "YOU’VE BEEN TAGGED IN A COMMUNICATION " + args.Corrective.AutoCode);
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {

                    Subject = "YOU’VE BEEN TAGGED IN A COMMUNICATION " + args.Corrective.AutoCode,
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
            }
            else if (args.Status.Value == 43)
            {
                var sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
             //   await _appNotifier.SendMessageAsync(receiver.ToUserIdentifier(), $"One of the assigned tasks related to Corrective Action ({args.Corrective.AutoCode}) has been marked as completed by {sender.FullName}. The task will proceed with the next phase of the CA process.", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(
                       receiver.ToUserIdentifier(),
                       new LocalizableString("YouhavebeentaggedinacommunicationrelatedtoCorrectiveAction({0})", GRCConsts.LocalizationSourceName),
                       new Dictionary<string, object> { { "0", args.Corrective.AutoCode } },
                       Abp.Notifications.NotificationSeverity.Success);
                var ReasignedMessage = $"One of the assigned tasks related to Corrective Action ({args.Corrective.AutoCode}) has been marked as completed by {sender.FullName}. The task will proceed with the next phase of the CA process.";
                //  Email preparation
                var mailMessageReasigned = new StringBuilder();
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "TASK COMPLETION NOTIFICATION " + args.Corrective.AutoCode);
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessageReasigned.Replace("{EMAIL_LOGO_URL}", logoUrl);

                MailMessage mailReasigned = new MailMessage
                {

                    Subject = "TASK COMPLETION NOTIFICATION " + args.Corrective.AutoCode,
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
                var receiver = await UserManager.GetUserByIdAsync(args.UserId.Value);
                // In-app notification
                //await _appNotifier.SendMessageAsync(
                //    receiver.ToUserIdentifier(),
                //    $"A New Corrective Action {args.Corrective.AutoCode} has been assigned to you by {sender.FullName}",
                //    NotificationSeverity.Info
                //);
                await _appNotifier.SendMessageAsync(
                   receiver.ToUserIdentifier(),
                   new LocalizableString("ANewCorrectiveAction{0}hasbeenassignedtoyouby{1}", GRCConsts.LocalizationSourceName),
                   new Dictionary<string, object>{{ "0", args.Corrective.AutoCode },{ "1", sender.FullName }       },
                   Abp.Notifications.NotificationSeverity.Success);

               
                //  Email preparation
                var receiveMessage = $"Corrective Action ({args.Corrective.AutoCode}) has been submitted for your review, analysis, and further action.";
                var logoUrl = $"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={args.TenantId}&UserId={args.UserId.Value}";

                var mailMessage = new StringBuilder();

                mailMessage = await _userEmailer.RepalceNotificationBody(args.NotificationType, args.TenantId);
                mailMessage.Replace("{EMAIL_TITLE}", "NEW CORRECTIVE ACTION");
                mailMessage.Replace("{FullName}", receiver.FullName);
                mailMessage.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessage.Replace("{Corrective_Title}", receiveMessage);
                mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                mailMessage.Replace("{EMAIL_LOGO_URL}", logoUrl);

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




