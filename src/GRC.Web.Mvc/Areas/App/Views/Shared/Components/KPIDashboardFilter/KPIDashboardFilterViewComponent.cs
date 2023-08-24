using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.Authorization.Delegation;
using GRC.Authorization.Users.Delegation;
using GRC.Web.Areas.App.Models.Layout;
using GRC.Web.Views;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using GRC.Web.Areas.App.Models.KPIs;
using Abp.Application.Services.Dto;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;

namespace GRC.Web.Areas.App.Views.Shared.Components.KPIDashboardFilter
{
    public class KPIDashboardFilterViewComponent : GRCViewComponent
    {
        private readonly IKPIsAppService _kpIsAppService;
        private readonly IKPIDashboardFiltersAppService _kpiDashboardFiltersAppService;

        public KPIDashboardFilterViewComponent(
            IKPIsAppService kpIsAppService, IKPIDashboardFiltersAppService kpiDashboardFiltersAppService)
        {
            _kpIsAppService = kpIsAppService;
            _kpiDashboardFiltersAppService = kpiDashboardFiltersAppService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string widgetId,int? filterType, string chartType)
        {
            GetKPIDashboardFilterForEditOutput getKPIDashboardFilterForEditOutput;
            getKPIDashboardFilterForEditOutput = await _kpiDashboardFiltersAppService.GetKPIDashboardFilterForEdit(widgetId);
            //if (getKPIDashboardFilterForEditOutput.KPIDashboardFilter == null)
            //{
            //    getKPIDashboardFilterForEditOutput.KPIDashboardFilter.FirstStartDate = DateTime.Now.AddDays(-6);
            //    getKPIDashboardFilterForEditOutput.KPIDashboardFilter.FirstEndDate = DateTime.Now;
            //}
            var viewModel = new CreateOrEditKPIModalViewModel()
            {
                KPIlistUserList = await _kpIsAppService.UserListWithDepartment(),
                KPIList = await _kpIsAppService.GetAllKPITableDropdown(),
                WidgetId= widgetId,
                ChartTypes=chartType,
                FilterType=filterType,
                KPIDashboardFilter= getKPIDashboardFilterForEditOutput.KPIDashboardFilter
            };
            return View(viewModel);
        }
    }
}
