using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Authorization;
using GRC.DashboardCustomization;
using GRC.Web.DashboardCustomization;
using System.Threading.Tasks;
using GRC.Authorization.Users;
using Abp.Domain.Repositories;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Tenant_Dashboard)]
    public class TenantDashboardController : CustomizableDashboardControllerBase
    {
        private readonly IRepository<User, long> _userRepository;

        public TenantDashboardController(IRepository<User, long> userRepository,DashboardViewConfiguration dashboardViewConfiguration, IDashboardCustomizationAppService dashboardCustomizationAppService) 
            : base(dashboardViewConfiguration, dashboardCustomizationAppService)
        {
            _userRepository = userRepository;
        }

        public async Task<ActionResult> Index()
        {
            var user = await _userRepository.GetAsync((long)AbpSession.UserId);
            if(user.ActivateLogin == true)
            {
                return await GetView(GRCDashboardCustomizationConsts.DashboardNames.DefaultTenantDashboard);

            }
            else
            {
                return await GetView(GRCDashboardCustomizationConsts.DashboardNames.DefaultTenantDashboard);

            }
        }
    }
}