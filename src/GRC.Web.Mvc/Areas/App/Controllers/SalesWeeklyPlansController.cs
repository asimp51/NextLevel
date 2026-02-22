using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesWeeklyPlans;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesWeeklyPlans)]
    public class SalesWeeklyPlansController : GRCControllerBase
    {
        private readonly ISalesWeeklyPlansAppService _salesWeeklyPlansAppService;

        public SalesWeeklyPlansController(ISalesWeeklyPlansAppService salesWeeklyPlansAppService)
        {
            _salesWeeklyPlansAppService = salesWeeklyPlansAppService;

        }

        public async Task<ActionResult> Index()
        {
            var model = new SalesWeeklyPlansViewModel
            {
                FilterText = "",
                SalesPersonsList = await _salesWeeklyPlansAppService.GetSalesPersonsDropdown(),
                SalesTeamsList = await _salesWeeklyPlansAppService.GetSalesTeamsDropdown(),
                AllSalesTeamsList = await _salesWeeklyPlansAppService.GetAllSalesTeamsDropdown(),
                SalesAreaList = await _salesWeeklyPlansAppService.GetAllSalesAreaForTableDropdown(),
                BusinessSectorList = await _salesWeeklyPlansAppService.GetAllSalesCompanyTypeForTableDropdown()
            };

            return View(model);
        }

        public ActionResult ExecutionHub()
        {
            return View();
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Create, AppPermissions.Pages_SalesWeeklyPlans_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesWeeklyPlanForEditOutput getSalesWeeklyPlanForEditOutput;

            if (id.HasValue)
            {
                getSalesWeeklyPlanForEditOutput = await _salesWeeklyPlansAppService.GetSalesWeeklyPlanForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesWeeklyPlanForEditOutput = new GetSalesWeeklyPlanForEditOutput
                {
                    SalesWeeklyPlan = new CreateOrEditSalesWeeklyPlanDto()
                };
                getSalesWeeklyPlanForEditOutput.SalesWeeklyPlan.WeekStartDate = DateTime.Now;
                getSalesWeeklyPlanForEditOutput.SalesWeeklyPlan.WeekEndDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditSalesWeeklyPlanModalViewModel()
            {
                SalesWeeklyPlan = getSalesWeeklyPlanForEditOutput.SalesWeeklyPlan,
                UserName = getSalesWeeklyPlanForEditOutput.UserName,
                SalesWeeklyPlanUserList = await _salesWeeklyPlansAppService.GetAllUserForTableDropdown(),
                SalesArea = await _salesWeeklyPlansAppService.GetAllSalesAreaForTableDropdown(),
                SalesCompanyType = await _salesWeeklyPlansAppService.GetAllSalesCompanyTypeForTableDropdown(),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}