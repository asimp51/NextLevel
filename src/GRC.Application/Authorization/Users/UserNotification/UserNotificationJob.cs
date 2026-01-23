using System;
using System.Threading.Tasks;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Localization;
using Abp.Localization.Sources;
using GRC.Authorization.Users.Dto;

namespace GRC.Authorization.Users.UserNotification
{
    /// <summary>
    /// Background job for sending user-related email notifications
    /// (activation, password reset, email change request)
    /// </summary>
    public class UserNotificationJob : AsyncBackgroundJob<UserNotificationJobArgs>, ITransientDependency
    {
        private readonly IUserEmailer _userEmailer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<User, long> _userRepository;
        private readonly ILocalizationManager _localizationManager;

        public UserManager UserManager { get; set; }

        public UserNotificationJob(
            IUserEmailer userEmailer,
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<User, long> userRepository,
            ILocalizationManager localizationManager)
        {
            _userEmailer = userEmailer;
            _unitOfWorkManager = unitOfWorkManager;
            _userRepository = userRepository;
            _localizationManager = localizationManager;
        }

        protected override async Task ExecuteAsync(UserNotificationJobArgs args)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {
                    try
                    {
                        var user = await _userRepository.FirstOrDefaultAsync(args.UserId);
                        if (user == null)
                        {
                            Logger.Warn($"User not found for notification. UserId: {args.UserId}");
                            return;
                        }

                        switch (args.NotificationType)
                        {
                            case UserNotificationJobArgs.EmailActivation:
                                await _userEmailer.SendEmailActivationLinkAsync(user, args.Link, args.PlainPassword);
                                break;

                            case UserNotificationJobArgs.PasswordReset:
                                await _userEmailer.SendPasswordResetLinkAsync(user, args.Link);
                                break;

                            case UserNotificationJobArgs.EmailChangeRequest:
                                await _userEmailer.SendEmailChangeRequestLinkAsync(user, args.NewEmailAddress, args.Link);
                                break;

                            default:
                                Logger.Warn($"Unknown notification type: {args.NotificationType}");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error sending user notification email. UserId: {args.UserId}, Type: {args.NotificationType}", ex);
                    }
                }

                await uow.CompleteAsync();
            }
        }
    }
}
