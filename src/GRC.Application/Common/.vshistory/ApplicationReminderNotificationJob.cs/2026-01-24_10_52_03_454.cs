using Abp;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using GRC.Authorization.Users;
using GRC.Common.Dtos;
using GRC.Lookups;
using GRC.LookUps;
using GRC.Notifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace GRC.Common
{
    /// <summary>
    /// Background job for sending application reminder notifications via email and in-app notifications
    /// </summary>
    public class ApplicationReminderNotificationJob : AsyncBackgroundJob<ApplicationReminderNotificationJobArgs>, ITransientDependency
    {
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<ApplicationReminder> _applicationReminderRepository;
        private readonly IRepository<TblTeam, int> _teamRepository;
        private readonly IRepository<TblTeamMember> _teamMemberRepository;
        private readonly IAppNotifier _appNotifier;
        private readonly IEmailSender _emailSender;
        private readonly IUserEmailer _userEmailer;

        public UserManager UserManager { get; set; }

        public ApplicationReminderNotificationJob(
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<ApplicationReminder> applicationReminderRepository,
            IRepository<TblTeam, int> teamRepository,
            IRepository<TblTeamMember> teamMemberRepository,
            IAppNotifier appNotifier,
            IEmailSender emailSender,
            IUserEmailer userEmailer)
        {
            _unitOfWorkManager = unitOfWorkManager;
            _applicationReminderRepository = applicationReminderRepository;
            _teamRepository = teamRepository;
            _teamMemberRepository = teamMemberRepository;
            _appNotifier = appNotifier;
            _emailSender = emailSender;
            _userEmailer = userEmailer;
        }

        protected override async Task ExecuteAsync(ApplicationReminderNotificationJobArgs args)
        {
            await SendReminderNotificationAsync(args);
        }

        private async Task SendReminderNotificationAsync(ApplicationReminderNotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        User sender = null;
                        if (args.SenderId.HasValue)
                        {
                            sender = await UserManager.GetUserByIdAsync(args.SenderId.Value);
                        }

                        // Send to individual user
                        if (args.IsSingle == 1 && args.UserId.HasValue)
                        {
                            var user = await UserManager.GetUserByIdAsync(args.UserId.Value);
                            await SendNotificationToUser(user, args, sender);
                        }
                        // Send to team members
                        else if (args.IsSingle == 0 && args.TeamId.HasValue)
                        {
                            // Get all team members from TblTeamMember table
                            var teamMembers = await _teamMemberRepository.GetAll()
                                .Where(tm => tm.TblTeamId == args.TeamId.Value)
                                .ToListAsync();

                            foreach (var teamMember in teamMembers)
                            {
                                var user = await UserManager.GetUserByIdAsync(teamMember.UserId);
                                await SendNotificationToUser(user, args, sender);
                            }

                            // Also send to team manager if exists
                            var team = await _teamRepository.FirstOrDefaultAsync(args.TeamId.Value);
                            if (team != null && team.ManagerId.HasValue)
                            {
                                var manager = await UserManager.GetUserByIdAsync(team.ManagerId.Value);
                                await SendNotificationToUser(manager, args, sender);
                            }
                        }

                        // Send to external email if provided
                        if (!string.IsNullOrWhiteSpace(args.ExternalEmail))
                        {
                            await SendExternalEmailNotification(args, sender);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error sending reminder notification. ReminderId: {args.ReminderId}", ex);
                    }
                }
                await uow.CompleteAsync();
            }
        }

        private async Task SendNotificationToUser(User user, ApplicationReminderNotificationJobArgs args, User sender)
        {
            if (user == null) return;

            try
            {
                // Send in-app notification
                await _appNotifier.SendMessageAsync(
                    user.ToUserIdentifier(),
                    new LocalizableString("ReminderNotification", GRCConsts.LocalizationSourceName),
                    new Dictionary<string, object> { { "0", args.Message } },
                    NotificationSeverity.Info);

                // Send email notification
                var mailMessage = await _userEmailer.RepalceNotificationBody(5, args.TenantId); // 5 = Reminder notification type
                mailMessage.Replace("{EMAIL_TITLE}", "REMINDER NOTIFICATION");
                mailMessage.Replace("{FullName}", user.FullName);
                mailMessage.Replace("{Sender}", sender?.FullName ?? "System");
                mailMessage.Replace("{Message}", args.Message);
                mailMessage.Replace("{ReminderDate}", args.ReminderDate.ToString("dd MMM yyyy"));
                mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                var mail = new MailMessage
                {
                    Subject = "Reminder Notification",
                    Body = mailMessage.ToString(),
                    IsBodyHtml = true,
                    To = { user.EmailAddress }
                };

                if (sender != null && !string.IsNullOrEmpty(sender.EmailAddress))
                {
                    mail.From = new MailAddress(sender.EmailAddress);
                }

                await _emailSender.SendAsync(mail);
            }
            catch (Exception ex)
            {
                Logger.Error($"Error sending reminder to user {user.Id}. ReminderId: {args.ReminderId}", ex);
            }
        }

        private async Task SendExternalEmailNotification(ApplicationReminderNotificationJobArgs args, User sender)
        {
            try
            {
                var mailMessage = await _userEmailer.RepalceNotificationBody(5, args.TenantId); // 5 = Reminder notification type
                mailMessage.Replace("{EMAIL_TITLE}", "REMINDER NOTIFICATION");
                mailMessage.Replace("{FullName}", "Recipient");
                mailMessage.Replace("{Sender}", sender?.FullName ?? "System");
                mailMessage.Replace("{Message}", args.Message);
                mailMessage.Replace("{ReminderDate}", args.ReminderDate.ToString("dd MMM yyyy"));
                mailMessage.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                var mail = new MailMessage
                {
                    Subject = "Reminder Notification",
                    Body = mailMessage.ToString(),
                    IsBodyHtml = true,
                    To = { args.ExternalEmail }
                };

                if (sender != null && !string.IsNullOrEmpty(sender.EmailAddress))
                {
                    mail.From = new MailAddress(sender.EmailAddress);
                }

                await _emailSender.SendAsync(mail);
            }
            catch (Exception ex)
            {
                Logger.Error($"Error sending external reminder email to {args.ExternalEmail}. ReminderId: {args.ReminderId}", ex);
            }
        }
    }
}
