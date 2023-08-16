using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.Authorization.Delegation;
using GRC.Authorization.Users.Delegation;
using GRC.Web.Areas.App.Models.Layout;
using GRC.Web.Views;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using GRC.Web.Areas.App.Models.KPIs;

namespace GRC.Web.Areas.App.Views.Shared.Components.KPIDashboardFilter
{
    public class KPIDashboardFilterViewComponent : GRCViewComponent
    {
        private readonly IKPIsAppService _kpIsAppService;

        public KPIDashboardFilterViewComponent(
            IKPIsAppService kpIsAppService)
        {
            _kpIsAppService = kpIsAppService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string widgetId,int? filterType, string chartType)
        {
            var viewModel = new CreateOrEditKPIModalViewModel()
            {
                KPIlistUserList = await _kpIsAppService.UserListWithDepartment(),
                KPIList = await _kpIsAppService.GetAllKPITableDropdown(),
                WidgetId= widgetId,
                ChartTypes=chartType,
                FilterType=filterType,
            };
            return View(viewModel);
        }
    }
}
