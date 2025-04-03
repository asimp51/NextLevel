using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Auditing;
using Abp.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using GRC.Editions;
using GRC.MultiTenancy.Payments;
using GRC.Sessions.Dto;
using GRC.UiCustomization;
using GRC.Authorization.Delegation;
using Abp.Authorization.Users;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.MultiTenancy;
using Abp.Runtime;
using System.Security.Claims;
using GRC.Authorization.Users;
using System.Text.Json;
using Abp.Domain.Services;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.Organizations.Dto;
using GRC.Organizations;
using GRC.Storage;
using static Abp.Zero.Configuration.AbpZeroSettingNames;

namespace GRC.Sessions
{
    public class SessionAppService : GRCAppServiceBase, ISessionAppService
    {
        private readonly IUiThemeCustomizerFactory _uiThemeCustomizerFactory;
        private readonly ISubscriptionPaymentRepository _subscriptionPaymentRepository;
        private readonly IUserDelegationConfiguration _userDelegationConfiguration;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<BinaryObject, Guid> _binaryObjectRepository;

        public SessionAppService(
            IUiThemeCustomizerFactory uiThemeCustomizerFactory,
            ISubscriptionPaymentRepository subscriptionPaymentRepository,
            IUserDelegationConfiguration userDelegationConfiguration,
            IRepository<OrganizationUnit, long> organizationUnitRepository,
            IRepository<BinaryObject, Guid> binaryObjectRepository)
        {
            _uiThemeCustomizerFactory = uiThemeCustomizerFactory;
            _subscriptionPaymentRepository = subscriptionPaymentRepository;
            _userDelegationConfiguration = userDelegationConfiguration;
            _organizationUnitRepository = organizationUnitRepository;
            _binaryObjectRepository = binaryObjectRepository;
        }

        [DisableAuditing]
        public async Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations()
        {
            var output = new GetCurrentLoginInformationsOutput
            {
                Application = new ApplicationInfoDto
                {
                    Version = AppVersionHelper.Version,
                    ReleaseDate = AppVersionHelper.ReleaseDate,
                    Features = new Dictionary<string, bool>(),
                    Currency = GRCConsts.Currency,
                    CurrencySign = GRCConsts.CurrencySign,
                    AllowTenantsToChangeEmailSettings = GRCConsts.AllowTenantsToChangeEmailSettings,
                    UserDelegationIsEnabled = _userDelegationConfiguration.IsEnabled
                }
            };

           // var uiCustomizer = await _uiThemeCustomizerFactory.GetCurrentUiCustomizer();
          //  output.Theme = await uiCustomizer.GetUiSettings();

            if (AbpSession.TenantId.HasValue)
            {
                output.Tenant = ObjectMapper
                    .Map<TenantLoginInfoDto>(await TenantManager
                        .Tenants
                        .Include(t => t.Edition)
                        .FirstAsync(t => t.Id == AbpSession.GetTenantId()));
            }

            if (AbpSession.UserId.HasValue)
            {
                output.User = ObjectMapper.Map<UserLoginInfoDto>(await GetCurrentUserAsync());

                if(output.User.OrganizationUnitLogo !=null)
                {
                    var organizationUnits = await (from ou in _organizationUnitRepository.GetAll().OfType<OrganizationUnitExtended>()
                                                   join bo in _binaryObjectRepository.GetAll() on ou.LogoId equals bo.Id into oubo
                                                   from bo in oubo.DefaultIfEmpty() // Left join to include organization units without binary objects  
                                                   where ou.Id == output.User.OrganizationUnitLogo
                                                   select new OrganizationUnitDto
                                                   {
                                                       Id = ou.Id,
                                                       DisplayName = ou.DisplayName,
                                                       ParentId = ou.ParentId,
                                                       LogoId = ou.LogoId,
                                                       LogoFileType = ou.LogoFileType,
                                                       Image = bo.Bytes == null ? null : Convert.ToBase64String(bo.Bytes),
                                                       Bytes = bo.Bytes,
                                                       Code = ou.Code
                                                   }).FirstOrDefaultAsync();
                    output.OrganizationUnit = organizationUnits ?? new OrganizationUnitDto();
                }
                else
                {
                    output.OrganizationUnit = new OrganizationUnitDto();

                }
            }

            if (output.Tenant == null)
            {
                output.OrganizationUnit =  new OrganizationUnitDto();

                return output;
            }

            if (output.Tenant.Edition != null)
            {
                var lastPayment = await _subscriptionPaymentRepository.GetLastCompletedPaymentOrDefaultAsync(output.Tenant.Id, null, null);
                if (lastPayment != null)
                {
                    output.Tenant.Edition.IsHighestEdition = IsEditionHighest(output.Tenant.Edition.Id, lastPayment.GetPaymentPeriodType());
                }
            }

            output.Tenant.SubscriptionDateString = GetTenantSubscriptionDateString(output);
            output.Tenant.CreationTimeString = output.Tenant.CreationTime.ToString("d");

            return output;

        }

        private bool IsEditionHighest(int editionId, PaymentPeriodType paymentPeriodType)
        {
            var topEdition = GetHighestEditionOrNullByPaymentPeriodType(paymentPeriodType);
            if (topEdition == null)
            {
                return false;
            }

            return editionId == topEdition.Id;
        }

        private SubscribableEdition GetHighestEditionOrNullByPaymentPeriodType(PaymentPeriodType paymentPeriodType)
        {
            var editions = TenantManager.EditionManager.Editions;
            if (editions == null || !editions.Any())
            {
                return null;
            }

            var query = editions.Cast<SubscribableEdition>();

            switch (paymentPeriodType)
            {
                case PaymentPeriodType.Daily:
                    query = query.OrderByDescending(e => e.DailyPrice ?? 0); break;
                case PaymentPeriodType.Weekly:
                    query = query.OrderByDescending(e => e.WeeklyPrice ?? 0); break;
                case PaymentPeriodType.Monthly:
                    query = query.OrderByDescending(e => e.MonthlyPrice ?? 0); break;
                case PaymentPeriodType.Annual:
                    query = query.OrderByDescending(e => e.AnnualPrice ?? 0); break;
            }

            return query.FirstOrDefault();
        }

        private string GetTenantSubscriptionDateString(GetCurrentLoginInformationsOutput output)
        {
            return output.Tenant.SubscriptionEndDateUtc == null
                ? L("Unlimited")
                : output.Tenant.SubscriptionEndDateUtc?.ToString("d");
        }

        public async Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken()
        {
            if (AbpSession.UserId <= 0)
            {
                throw new Exception(L("ThereIsNoLoggedInUser"));
            }

            var user = await UserManager.GetUserAsync(AbpSession.ToUserIdentifier());
            user.SetSignInToken();
            return new UpdateUserSignInTokenOutput
            {
                SignInToken = user.SignInToken,
                EncodedUserId = Convert.ToBase64String(Encoding.UTF8.GetBytes(user.Id.ToString())),
                EncodedTenantId = user.TenantId.HasValue
                    ? Convert.ToBase64String(Encoding.UTF8.GetBytes(user.TenantId.Value.ToString()))
                    : ""
            };
        }
    }

    public class MyAppSession : ClaimsAbpSession, ITransientDependency
    {
        private const string OrganizationUnitClaimTypeName = "Application_OrganizationUnit";

        private readonly UserManager _userManager;
        public MyAppSession(
            IPrincipalAccessor principalAccessor,
            IMultiTenancyConfig multiTenancy,
            ITenantResolver tenantResolver,
            IAmbientScopeProvider<SessionOverride> sessionOverrideScopeProvider,
        UserManager userManager) :
            base(principalAccessor, multiTenancy, tenantResolver, sessionOverrideScopeProvider)
        {
            _userManager = userManager;
        }

        public string OrganizationUnit => PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == OrganizationUnitClaimTypeName)?.Value;

        public async Task SwitchOrganizationUnitAsync(UserOrganizationUnit newUserOrganizationUnit)
        {
            var oldOrganizationUnit = JsonSerializer.Deserialize<UserOrganizationUnit>(OrganizationUnit);

            SetOrganizationUnit(newUserOrganizationUnit.OrganizationUnitId.ToString());

            await _userManager.RemoveFromOrganizationUnitAsync(oldOrganizationUnit.UserId, oldOrganizationUnit.OrganizationUnitId);
        }

        public void SetOrganizationUnit(string newOrganizationUnit)
        {
            var identity = PrincipalAccessor.Principal?.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var oldOrganizationUnitClaim = identity.FindFirst(OrganizationUnitClaimTypeName);
                if (oldOrganizationUnitClaim != null)
                {
                    identity.RemoveClaim(oldOrganizationUnitClaim);
                }

                identity.AddClaim(new Claim(OrganizationUnitClaimTypeName, newOrganizationUnit));
            }
        }
    }

    public partial class OrganizationUnitManager 
    {
        private readonly MyAppSession _myAppSession;
        private readonly UserManager _userManager;

        public OrganizationUnitManager(MyAppSession myAppSession, UserManager userManager)
        {
            _myAppSession = myAppSession;
            _userManager = userManager;
        }

        public async Task SwitchOrganizationUnitAsync(UserOrganizationUnit newUserOrganizationUnit)
        {
            var oldOrganizationUnit = JsonSerializer.Deserialize<UserOrganizationUnit>(_myAppSession.OrganizationUnit);

            _myAppSession.SetOrganizationUnit(newUserOrganizationUnit.OrganizationUnitId.ToString());

            if (oldOrganizationUnit != null)
            {
                await _userManager.RemoveFromOrganizationUnitAsync(oldOrganizationUnit.UserId, oldOrganizationUnit.OrganizationUnitId);
            }

            await _userManager.AddToOrganizationUnitAsync(newUserOrganizationUnit.UserId, newUserOrganizationUnit.OrganizationUnitId);
        }
    }
}