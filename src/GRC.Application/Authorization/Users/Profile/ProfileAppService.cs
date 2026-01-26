using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using Abp;
using Abp.Auditing;
using Abp.Authorization;
using Abp.BackgroundJobs;
using Abp.Configuration;
using Abp.Extensions;
using Abp.Localization;
using Abp.Runtime.Caching;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.UI;
using Abp.Zero.Configuration;
using Microsoft.AspNetCore.Identity;
using GRC.Authentication.TwoFactor.Google;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Profile.Cache;
using GRC.Authorization.Users.Profile.Dto;
using GRC.Configuration;
using GRC.Friendships;
using GRC.Gdpr;
using GRC.Net.Sms;
using GRC.Security;
using GRC.Storage;
using GRC.Timing;
using AutoMapper;
using GRC.Url;
using System.Collections.Generic;
using Abp.Authorization.Users;
using GRC.Organizations;
using GRC.Sessions;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.MultiTenancy;
using GRC.StoreProcedure;
using GRC.EntityFrameworkCore.StoreProcedure;
using Microsoft.Data.SqlClient;
using GRC.MRM.Dtos;
using GRC.Organizations.Dto;
using GRC.Dto;
using GRC.Authorization.Users.UserNotification;

namespace GRC.Authorization.Users.Profile
{
    [AbpAuthorize]
    public class ProfileAppService : GRCAppServiceBase, IProfileAppService
    {
        public IAppUrlService AppUrlService { get; set; }

        private const int MaxProfilePictureBytes = 5242880; //5MB
        private readonly IBinaryObjectManager _binaryObjectManager;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IFriendshipManager _friendshipManager;
        private readonly GoogleTwoFactorAuthenticateService _googleTwoFactorAuthenticateService;
        private readonly ISmsSender _smsSender;
        private readonly ICacheManager _cacheManager;
        private readonly ITempFileCacheManager _tempFileCacheManager;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ProfileImageServiceFactory _profileImageServiceFactory;
        private readonly IUserEmailer _userEmailer;
        private readonly ISettingStore _settingStore;
        private readonly ITypedCache<string, Dictionary<string, SettingInfo>> _userSettingCache;
        private readonly Sessions.OrganizationUnitManager _organizationUnitManager;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        public ProfileAppService(
            IBinaryObjectManager binaryObjectManager,
            ITimeZoneService timezoneService,
            IFriendshipManager friendshipManager,
            GoogleTwoFactorAuthenticateService googleTwoFactorAuthenticateService,
            ISmsSender smsSender,
            ICacheManager cacheManager,
            ITempFileCacheManager tempFileCacheManager,
            IBackgroundJobManager backgroundJobManager,
            ProfileImageServiceFactory profileImageServiceFactory,
            IUserEmailer userEmailer,
            ISettingStore settingStore,
           Sessions.OrganizationUnitManager organizationUnitManager,
           IStoreProcedureRepository storeProcedureRepository,
           IRepository<OrganizationUnitExtended, long> organizationUnitRepository,
           IRepository<User, long> lookup_userRepository)
        {
            _storeProcedureRepository = storeProcedureRepository;
            _organizationUnitManager = organizationUnitManager;
            _organizationUnitRepository = organizationUnitRepository;
            _binaryObjectManager = binaryObjectManager;
            _timeZoneService = timezoneService;
            _friendshipManager = friendshipManager;
            _googleTwoFactorAuthenticateService = googleTwoFactorAuthenticateService;
            _smsSender = smsSender;
            _cacheManager = cacheManager;
            _tempFileCacheManager = tempFileCacheManager;
            _backgroundJobManager = backgroundJobManager;
            _profileImageServiceFactory = profileImageServiceFactory;
            _userEmailer = userEmailer;
            _settingStore = settingStore;
            _userSettingCache = cacheManager.GetUserSettingsCache();
            _lookup_userRepository = lookup_userRepository;
            AppUrlService = NullAppUrlService.Instance;
        }

        [DisableAuditing]
        public async Task<CurrentUserProfileEditDto> GetCurrentUserProfileForEdit()
        {
            var user = await GetCurrentUserAsync();
            var userProfileEditDto = ObjectMapper.Map<CurrentUserProfileEditDto>(user);

            userProfileEditDto.QrCodeSetupImageUrl = user.GoogleAuthenticatorKey != null
                ? _googleTwoFactorAuthenticateService.GenerateSetupCode("NextLevel",
                    user.EmailAddress, user.GoogleAuthenticatorKey, 300, 300).QrCodeSetupImageUrl
                : "";
            userProfileEditDto.IsGoogleAuthenticatorEnabled = user.GoogleAuthenticatorKey != null;

            if (!Clock.SupportsMultipleTimezone)
            {
                return userProfileEditDto;
            }

            userProfileEditDto.Timezone = await SettingManager.GetSettingValueAsync(TimingSettingNames.TimeZone);

            var defaultTimeZoneId = await _timeZoneService.GetDefaultTimezoneAsync(
                SettingScopes.User,
                AbpSession.TenantId
            );

            if (userProfileEditDto.Timezone == defaultTimeZoneId)
            {
                userProfileEditDto.Timezone = string.Empty;
            }

            return userProfileEditDto;
        }

        public async Task DisableGoogleAuthenticator(VerifyAuthenticatorCodeInput input)
        {
            var result = await VerifyAuthenticatorCode(input);

            if (!result)
            {
                throw new UserFriendlyException(L("InvalidVerificationCode"));
            }

            var user = await GetCurrentUserAsync();

            user.GoogleAuthenticatorKey = null;
            user.RecoveryCode = null;
        }

        public async Task<UpdateGoogleAuthenticatorKeyOutput> ViewRecoveryCodes(VerifyAuthenticatorCodeInput input)
        {
            var verified = await VerifyAuthenticatorCodeInternal(input);

            if (!verified)
            {
                throw new UserFriendlyException(L("InvalidVerificationCode"));
            }

            var user = await GetCurrentUserAsync();

            var mergedCodes = user.RecoveryCode ?? "";
            var splitCodes = mergedCodes.Split(';');

            return new UpdateGoogleAuthenticatorKeyOutput
            {
                RecoveryCodes = splitCodes
            };
        }

        public async Task<GenerateGoogleAuthenticatorKeyOutput> GenerateGoogleAuthenticatorKey()
        {
            var user = await GetCurrentUserAsync();
            var googleAuthenticatorKey = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10);

            return new GenerateGoogleAuthenticatorKeyOutput
            {
                GoogleAuthenticatorKey = googleAuthenticatorKey,
                QrCodeSetupImageUrl = _googleTwoFactorAuthenticateService.GenerateSetupCode(
                    "NextLevel",
                    user.EmailAddress, googleAuthenticatorKey, 195, 195).QrCodeSetupImageUrl
            };
        }

        public async Task<UpdateGoogleAuthenticatorKeyOutput> UpdateGoogleAuthenticatorKey(
            UpdateGoogleAuthenticatorKeyInput input)
        {
            var verified = await VerifyAuthenticatorCodeInternal(new VerifyAuthenticatorCodeInput
            {
                Code = input.AuthenticatorCode,
                GoogleAuthenticatorKey = input.GoogleAuthenticatorKey
            });

            if (!verified)
            {
                throw new UserFriendlyException(L("InvalidVerificationCode"));
            }

            var user = await GetCurrentUserAsync();
            user.GoogleAuthenticatorKey = input.GoogleAuthenticatorKey;

            var recoveryCodes = await UserManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

            CheckErrors(await UserManager.UpdateAsync(user));

            return new UpdateGoogleAuthenticatorKeyOutput
            {
                RecoveryCodes = recoveryCodes
            };
        }

        public async Task SendVerificationSms(SendVerificationSmsInputDto input)
        {
            var code = RandomHelper.GetRandom(100000, 999999).ToString();
            var cacheKey = AbpSession.ToUserIdentifier().ToString();
            var cacheItem = new SmsVerificationCodeCacheItem
            {
                Code = code
            };

            await _cacheManager.GetSmsVerificationCodeCache().SetAsync(
                cacheKey,
                cacheItem
            );

            await _smsSender.SendAsync(input.PhoneNumber, L("SmsVerificationMessage", code));
        }

        public async Task VerifySmsCode(VerifySmsCodeInputDto input)
        {
            var cacheKey = AbpSession.ToUserIdentifier().ToString();
            var cash = await _cacheManager.GetSmsVerificationCodeCache().GetOrDefaultAsync(cacheKey);

            if (cash == null)
            {
                throw new Exception("Phone number confirmation code is not found in cache !");
            }

            if (input.Code != cash.Code)
            {
                throw new UserFriendlyException(L("WrongSmsVerificationCode"));
            }

            var user = await UserManager.GetUserAsync(AbpSession.ToUserIdentifier());
            user.IsPhoneNumberConfirmed = true;
            user.PhoneNumber = input.PhoneNumber;
            await UserManager.UpdateAsync(user);
        }

        public async Task PrepareCollectedData()
        {
            await _backgroundJobManager.EnqueueAsync<UserCollectedDataPrepareJob, UserIdentifier>(
                AbpSession.ToUserIdentifier()
            );
        }

        public async Task<OrganizationUnitDto> UpdateDiscriminator(long Id)
        {
            //var query = $"EXEC UpdateDiscriminator @Id = '{Id}', @TenantId = '{AbpSession.TenantId ?? 0}'";
            //await _storeProcedureRepository.SetStoreProcedureService(query);
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                                new  SqlParameter("@Id", Id)

            };
            var data = ObjectMapper.Map<List<OrganizationUnitDto>>(await _storeProcedureRepository.GetStoreProcedureService("UpdateDiscriminator", parameters));
            return data[0];
        }

        public async Task UpdateCurrentUserProfile(CurrentUserProfileEditDto input)
        {
            var user = await GetCurrentUserAsync();

            if (user.PhoneNumber != input.PhoneNumber)
            {
                input.IsPhoneNumberConfirmed = false;
            }
            else if (user.IsPhoneNumberConfirmed)
            {
                input.IsPhoneNumberConfirmed = true;
            }

            if (user.EmailAddress != input.EmailAddress)
            {
                // Send email via background job
                await _backgroundJobManager.EnqueueAsync<UserNotificationJob, UserNotificationJobArgs>(
                    new UserNotificationJobArgs
                    {
                        TenantId = AbpSession.TenantId,
                        UserId = user.Id,
                        NotificationType = UserNotificationJobArgs.EmailChangeRequest,
                        Link = AppUrlService.CreateEmailChangeRequestUrlFormat(AbpSession.TenantId),
                        NewEmailAddress = input.EmailAddress
                    });

                input.EmailAddress = user.EmailAddress;
            }

            ObjectMapper.Map(input, user);
            CheckErrors(await UserManager.UpdateAsync(user));

            if (Clock.SupportsMultipleTimezone)
            {
                if (input.Timezone.IsNullOrEmpty())
                {
                    var defaultValue =
                        await _timeZoneService.GetDefaultTimezoneAsync(SettingScopes.User, AbpSession.TenantId);
                    await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(),
                        TimingSettingNames.TimeZone, defaultValue);
                }
                else
                {
                    await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(),
                        TimingSettingNames.TimeZone, input.Timezone);
                }
            }
        }

        public async Task ChangePassword(ChangePasswordInput input)
        {
            await UserManager.InitializeOptionsAsync(AbpSession.TenantId);

            var user = await GetCurrentUserAsync();
            if (await UserManager.CheckPasswordAsync(user, input.CurrentPassword))
            {
                CheckErrors(await UserManager.ChangePasswordAsync(user, input.NewPassword));
            }
            else
            {
                CheckErrors(IdentityResult.Failed(new IdentityError
                {
                    Description = "Incorrect password."
                }));
            }
        }

        public async Task UpdateProfilePicture(UpdateProfilePictureInput input)
        {
            var userId = AbpSession.GetUserId();
            if (input.UserId.HasValue && input.UserId.Value != userId)
            {
                await CheckUpdateUsersProfilePicturePermission();
                userId = input.UserId.Value;
            }

            await UpdateProfilePictureForUser(userId, input);
        }

        public async Task ChangeLogo(LogoDto input)
        {
            // var Ou = await _organizationUnitRepository.FirstOrDefaultAsync(c => c.Id == input.OrganizationUnitId);
            var User = await _lookup_userRepository.FirstOrDefaultAsync(c => c.Id == input.UserId);
            User.OrganizationUnitLogo = (int)input.OrganizationUnitId;
            await _lookup_userRepository.UpdateAsync(User);

        }

        public async Task UpdateLogo(UpdateProfilePictureInput input)
        {
            await UpdateLogoForOrganisationUnit(input);
        }

        private async Task UpdateLogoForOrganisationUnit(UpdateProfilePictureInput input)
        {


            byte[] byteArray;

            var imageBytes = _tempFileCacheManager.GetFile(input.FileToken);

            if (imageBytes == null)
            {
                throw new UserFriendlyException("There is no such image file with the token: " + input.FileToken);
            }

            byteArray = imageBytes;

            if (byteArray.Length > MaxProfilePictureBytes)
            {
                throw new UserFriendlyException(L("ResizedProfilePicture_Warn_SizeLimit",
                    AppConsts.ResizedMaxProfilePictureBytesUserFriendlyValue));
            }

            var OU = await _organizationUnitRepository.FirstOrDefaultAsync((int)input.OrganizationUnitId);

            if (OU.LogoId.HasValue)
            {
                await _binaryObjectManager.DeleteAsync((Guid)OU.LogoId);
            }

            var storedFile = new BinaryObject(OU.TenantId, byteArray,
               $"Company Logo of {OU.DisplayName}. {DateTime.UtcNow}");
            await _binaryObjectManager.SaveAsync(storedFile);

            OU.LogoId = storedFile.Id;
            OU.LogoFileType = input.ContentType;
        }

        public async Task<bool> VerifyAuthenticatorCode(VerifyAuthenticatorCodeInput input)
        {
            var result = await VerifyAuthenticatorCodeInternal(input);
            return result;
        }

        private async Task<bool> VerifyAuthenticatorCodeInternal(VerifyAuthenticatorCodeInput input)
        {
            var user = await GetCurrentUserAsync();

            var isValid = _googleTwoFactorAuthenticateService.ValidateTwoFactorPin(
                user.GoogleAuthenticatorKey ?? input.GoogleAuthenticatorKey,
                input.Code
            );

            if (isValid)
            {
                return true;
            }

            isValid = (await UserManager.RedeemTwoFactorRecoveryCodeAsync(user, input.Code)).Succeeded;

            return isValid;
        }

        private async Task CheckUpdateUsersProfilePicturePermission()
        {
            var permissionToChangeAnotherUsersProfilePicture = await PermissionChecker.IsGrantedAsync(
                AppPermissions.Pages_Administration_Users_ChangeProfilePicture
            );

            if (!permissionToChangeAnotherUsersProfilePicture)
            {
                var localizedPermissionName = L("UpdateUsersProfilePicture");
                throw new AbpAuthorizationException(
                    string.Format(
                        L("AllOfThesePermissionsMustBeGranted"),
                        localizedPermissionName
                    )
                );
            }
        }

        private async Task UpdateProfilePictureForUser(long userId, UpdateProfilePictureInput input)
        {
            var userIdentifier = new UserIdentifier(AbpSession.TenantId, userId);
            var allowToUseGravatar = await SettingManager.GetSettingValueForUserAsync<bool>(
                AppSettings.UserManagement.AllowUsingGravatarProfilePicture,
                user: userIdentifier
            );

            if (!allowToUseGravatar)
            {
                input.UseGravatarProfilePicture = false;
            }

            await SettingManager.ChangeSettingForUserAsync(
                userIdentifier,
                AppSettings.UserManagement.UseGravatarProfilePicture,
                input.UseGravatarProfilePicture.ToString().ToLowerInvariant()
            );

            if (input.UseGravatarProfilePicture)
            {
                return;
            }

            byte[] byteArray;

            var imageBytes = _tempFileCacheManager.GetFile(input.FileToken);

            if (imageBytes == null)
            {
                throw new UserFriendlyException("There is no such image file with the token: " + input.FileToken);
            }

            byteArray = imageBytes;

            if (byteArray.Length > MaxProfilePictureBytes)
            {
                throw new UserFriendlyException(L("ResizedProfilePicture_Warn_SizeLimit",
                    AppConsts.ResizedMaxProfilePictureBytesUserFriendlyValue));
            }

            var user = await UserManager.GetUserByIdAsync(userIdentifier.UserId);

            if (user.ProfilePictureId.HasValue)
            {
                await _binaryObjectManager.DeleteAsync(user.ProfilePictureId.Value);
            }

            var storedFile = new BinaryObject(userIdentifier.TenantId, byteArray,
               $"Profile picture of user {userIdentifier.UserId}. {DateTime.UtcNow}");
            await _binaryObjectManager.SaveAsync(storedFile);

            user.ProfilePictureId = storedFile.Id;
        }


        [AbpAllowAnonymous]
        public async Task<GetPasswordComplexitySettingOutput> GetPasswordComplexitySetting()
        {
            var passwordComplexitySetting = new PasswordComplexitySetting
            {
                RequireDigit =
                    await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement
                        .PasswordComplexity.RequireDigit),
                RequireLowercase =
                    await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement
                        .PasswordComplexity.RequireLowercase),
                RequireNonAlphanumeric =
                    await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement
                        .PasswordComplexity.RequireNonAlphanumeric),
                RequireUppercase =
                    await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement
                        .PasswordComplexity.RequireUppercase),
                RequiredLength =
                    await SettingManager.GetSettingValueAsync<int>(AbpZeroSettingNames.UserManagement.PasswordComplexity
                        .RequiredLength)
            };

            return new GetPasswordComplexitySettingOutput
            {
                Setting = passwordComplexitySetting
            };
        }

        [DisableAuditing]
        public async Task<GetProfilePictureOutput> GetProfilePicture()
        {
            using (var profileImageService = await _profileImageServiceFactory.Get(AbpSession.ToUserIdentifier()))
            {
                var profilePictureContent = await profileImageService.Object.GetProfilePictureContentForUser(
                    AbpSession.ToUserIdentifier()
                );

                return new GetProfilePictureOutput(profilePictureContent);
            }
        }

        [AbpAllowAnonymous]
        public async Task<GetProfilePictureOutput> GetProfilePictureByUserName(string username)
        {
            var user = await UserManager.FindByNameAsync(username);
            if (user == null)
            {
                return new GetProfilePictureOutput(string.Empty);
            }

            var userIdentifier = new UserIdentifier(AbpSession.TenantId, user.Id);
            using (var profileImageService = await _profileImageServiceFactory.Get(userIdentifier))
            {
                var profileImage = await profileImageService.Object.GetProfilePictureContentForUser(userIdentifier);
                return new GetProfilePictureOutput(profileImage);
            }
        }

        public async Task<GetProfilePictureOutput> GetFriendProfilePicture(GetFriendProfilePictureInput input)
        {
            var friendUserIdentifier = input.ToUserIdentifier();
            var friendShip = await _friendshipManager.GetFriendshipOrNullAsync(
                AbpSession.ToUserIdentifier(),
                friendUserIdentifier
            );

            if (friendShip == null)
            {
                return new GetProfilePictureOutput(string.Empty);
            }


            using (var profileImageService = await _profileImageServiceFactory.Get(friendUserIdentifier))
            {
                var image = await profileImageService.Object.GetProfilePictureContentForUser(friendUserIdentifier);
                return new GetProfilePictureOutput(image);
            }
        }

        [AbpAllowAnonymous]
        public async Task<GetProfilePictureOutput> GetProfilePictureByUser(long userId)
        {
            var userIdentifier = new UserIdentifier(AbpSession.TenantId, userId);
            using (var profileImageService = await _profileImageServiceFactory.Get(userIdentifier))
            {
                var profileImage = await profileImageService.Object.GetProfilePictureContentForUser(userIdentifier);
                return new GetProfilePictureOutput(profileImage);
            }
        }

        public async Task ChangeLanguage(ChangeUserLanguageDto input)
        {
            var languageSetting = await _settingStore.GetSettingOrNullAsync(
                AbpSession.TenantId,
                AbpSession.GetUserId(),
                LocalizationSettingNames.DefaultLanguage
            );

            if (languageSetting == null)
            {
                await _settingStore.CreateAsync(new SettingInfo(
                    AbpSession.TenantId,
                    AbpSession.UserId,
                    LocalizationSettingNames.DefaultLanguage,
                    input.LanguageName
                ));
            }
            else
            {
                await _settingStore.UpdateAsync(new SettingInfo(
                    AbpSession.TenantId,
                    AbpSession.UserId,
                    LocalizationSettingNames.DefaultLanguage,
                    input.LanguageName
                ));
            }

            await _userSettingCache.RemoveAsync(AbpSession.ToUserIdentifier().ToString());
        }

        private async Task<byte[]> GetProfilePictureByIdOrNull(Guid profilePictureId)
        {
            var file = await _binaryObjectManager.GetOrNullAsync(profilePictureId);
            if (file == null)
            {
                return null;
            }

            return file.Bytes;
        }

        private async Task<GetProfilePictureOutput> GetProfilePictureByIdInternal(Guid profilePictureId)
        {
            var bytes = await GetProfilePictureByIdOrNull(profilePictureId);
            if (bytes == null)
            {
                return new GetProfilePictureOutput(string.Empty);
            }

            return new GetProfilePictureOutput(Convert.ToBase64String(bytes));
        }

        public async Task ChangeOrganizationUnit(UserOrganizationUnit newUserOrganizationUnit)
        {
            await _organizationUnitManager.SwitchOrganizationUnitAsync(newUserOrganizationUnit);
        }
    }
}