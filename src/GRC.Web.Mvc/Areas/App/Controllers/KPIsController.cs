using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIs;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.MOC.Dtos;
using System.Linq;
using GRC.DashboardCustomization;
using GRC.Web.DashboardCustomization;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIs)]
    public class KPIsController : CustomizableDashboardControllerBase
    {
        private readonly IKPIsAppService _kpIsAppService;
        public KPIsController(IKPIsAppService kpIsAppService,DashboardViewConfiguration dashboardViewConfiguration, IDashboardCustomizationAppService dashboardCustomizationAppService)
            : base(dashboardViewConfiguration, dashboardCustomizationAppService)
        {
            _kpIsAppService = kpIsAppService;

        }
       

        public ActionResult Index()
        {
            var model = new KPIsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
		public ActionResult Setup()
		{
			var model = new KPIsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIs_Create, AppPermissions.Pages_Administration_KPIs_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetKPIForEditOutput getKPIForEditOutput;

            if (id.HasValue)
            {
                getKPIForEditOutput = await _kpIsAppService.GetKPIForEdit(new EntityDto { Id = (int)id });
				if (getKPIForEditOutput.KPI.WorkingDays != null)
				{
					getKPIForEditOutput.KPI.WorkingDaysList = getKPIForEditOutput.KPI.WorkingDays.Split(',').Select(int.Parse).ToArray();
				}
			}
			else
			{
				getKPIForEditOutput = new GetKPIForEditOutput
				{
                    KPI = new CreateOrEditKPIDto()
                };
            }

            var viewModel = new CreateOrEditKPIModalViewModel()
            {
                KPI = getKPIForEditOutput.KPI,
                OrganizationUnitDisplayName = getKPIForEditOutput.OrganizationUnitDisplayName,
                KPIOrganizationUnitList = await _kpIsAppService.GetAllOrganizationUnitForTableDropdown(),
				KPIlistUserList = await _kpIsAppService.UserListWithDepartment(),
                KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
                KPIList= await _kpIsAppService.GetAllKPITableDropdown(),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewKPIModal(int id)
        {
            var getKPIForViewDto = await _kpIsAppService.GetKPIForView(id);

            var model = new KPIViewModel()
            {
                KPI = getKPIForViewDto.KPI
                ,
                OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName

            };

            return PartialView("_ViewKPIModal", model);
        }

		public async Task<PartialViewResult> GetKpi(int id)
		{
			var getKPIForViewDto = await _kpIsAppService.GetKPIForView(id);

			var model = new KPIViewModel()
			{
                KPI = getKPIForViewDto.KPI,
                OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName,

            };

            return PartialView("_GetKpi", model);
		}

        public async Task<PartialViewResult> GetAllKPI(int? categoryId)
        {
            var getKPIForViewDto = await _kpIsAppService.GetAllKPI(categoryId);

            //var model = new KPIViewModel()
            //{
            //    KPI = getKPIForViewDto.KPI,
            //    OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName,
            //    KPIEntry = getKPIForViewDto.KPIEntry

            //};

            return PartialView("_GetKPIData", getKPIForViewDto);
        }

		public async Task<JsonResult> GetAllKPIData(int? Freq,string[] entryDates)
		{
			var getKPIForViewDto = await _kpIsAppService.GetAllKPIData(Freq, entryDates);

            var model = new KPIViewModel()
            {
				KPIList = getKPIForViewDto.KPIList,
				KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
                FinancialYearMonth= getKPIForViewDto.FinancialYearMonth,
                StartDayOfWeek = getKPIForViewDto.StartDayOfWeek,
            };

            return Json(model);
		}

        [HttpPost]
        public async Task<ViewComponentResult> GetKPIDataView(KPIDataViewModel obj)
        {

            return ViewComponent("KPIData", new { data = obj });


        }

        public async Task<PartialViewResult> GetDashboard()
        {
            
            return await GetPartialView(GRCDashboardCustomizationConsts.DashboardNames.DefaultKPIDashboard);

        }

    }
}