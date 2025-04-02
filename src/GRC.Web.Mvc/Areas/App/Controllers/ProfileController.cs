using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Configuration;
using Abp.MultiTenancy;
using Microsoft.AspNetCore.Mvc;
using GRC.Authorization.Users.Profile;
using GRC.Configuration;
using GRC.Timing;
using GRC.Timing.Dto;
using GRC.Web.Areas.App.Models.Profile;
using GRC.Web.Controllers;
using GRC.Authorization.Users.Profile.Dto;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.Organizations;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class ProfileController : GRCControllerBase
    {
        private readonly IProfileAppService _profileAppService;
        private readonly ITimingAppService _timingAppService;
        private readonly ITenantCache _tenantCache;
        private readonly IOrganizationUnitAppService _OrganizationUnitAppService;

        public ProfileController(
            IProfileAppService profileAppService,
            ITimingAppService timingAppService, 
            ITenantCache tenantCache,
           IOrganizationUnitAppService organizationUnitAppService)
        {
            _profileAppService = profileAppService;
            _timingAppService = timingAppService;
            _tenantCache = tenantCache;
            _OrganizationUnitAppService = organizationUnitAppService;

        }

        public async Task<PartialViewResult> MySettingsModal()
        {
            var output = await _profileAppService.GetCurrentUserProfileForEdit();
            var viewModel = ObjectMapper.Map<MySettingsViewModel>(output);
            viewModel.TimezoneItems = await _timingAppService.GetTimezoneComboboxItems(new GetTimezoneComboboxItemsInput
            {
                DefaultTimezoneScope = SettingScopes.User,
                SelectedTimezoneId = output.Timezone
            });
            viewModel.SmsVerificationEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.SmsVerificationEnabled);

            return PartialView("_MySettingsModal", viewModel);
        }

        public async Task<PartialViewResult> TwoFactorAuthenticationModal()
        {
            var result = await _profileAppService.GenerateGoogleAuthenticatorKey();

            return PartialView("_TwoFactorAuthentication", result);
        }

        public PartialViewResult ViewRecoveryCodesModal()
        {
            return PartialView("_ViewRecoveryCodesModal");
        }

        public PartialViewResult RemoveAuthenticatorModal()
        {
            return PartialView("_RemoveAuthenticatorModal");
        }

        public PartialViewResult ChangePictureModal()
        {
            return PartialView("_ChangePictureModal");
        }

        public async Task<PartialViewResult> AddUserLogoModal()
        {
            var OrganizationUnitList = await _OrganizationUnitAppService.GetOrganizationUnit();

            ViewBag.OrganizationUnitList = OrganizationUnitList;
            return PartialView("_AddUserLogoModal", OrganizationUnitList);
        }

        public async Task<PartialViewResult> ChangeLogoModal(long OUId)
        {
           var OU= await _profileAppService.UpdateDiscriminator(OUId);

            ViewBag.OULogoId = OU.LogoId;
            ViewBag.OrganizationId = OUId;
            return PartialView("_ChangeLogoModal");
        }

        public PartialViewResult ChangePasswordModal()
        {
            return PartialView("_ChangePasswordModal");
        }

       

        public PartialViewResult SmsVerificationModal()
        {
            return PartialView("_SmsVerificationModal");
        }


        public PartialViewResult LinkedAccountsModal()
        {
            return PartialView("_LinkedAccountsModal");
        }

        public PartialViewResult LinkAccountModal()
        {
            ViewBag.TenancyName = GetTenancyNameOrNull();
            return PartialView("_LinkAccountModal");
        }

        public PartialViewResult UserDelegationsModal()
        {
            return PartialView("_UserDelegationsModal");
        }

        public PartialViewResult CreateNewUserDelegationModal()
        {
            return PartialView("_CreateNewUserDelegationModal");
        }

        private string GetTenancyNameOrNull()
        {
            if (!AbpSession.TenantId.HasValue)
            {
                return null;
            }

            return _tenantCache.GetOrNull(AbpSession.TenantId.Value)?.TenancyName;
        }
    }
}