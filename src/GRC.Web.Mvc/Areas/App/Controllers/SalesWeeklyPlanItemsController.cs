using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesWeeklyPlanItems;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems)]
    public class SalesWeeklyPlanItemsController : GRCControllerBase
    {
        private readonly ISalesWeeklyPlanItemsAppService _salesWeeklyPlanItemsAppService;

        public SalesWeeklyPlanItemsController(ISalesWeeklyPlanItemsAppService salesWeeklyPlanItemsAppService)
        {
            _salesWeeklyPlanItemsAppService = salesWeeklyPlanItemsAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesWeeklyPlanItemsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems_Create, AppPermissions.Pages_SalesWeeklyPlanItems_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesWeeklyPlanItemForEditOutput getSalesWeeklyPlanItemForEditOutput;

            if (id.HasValue)
            {
                getSalesWeeklyPlanItemForEditOutput = await _salesWeeklyPlanItemsAppService.GetSalesWeeklyPlanItemForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesWeeklyPlanItemForEditOutput = new GetSalesWeeklyPlanItemForEditOutput
                {
                    SalesWeeklyPlanItem = new CreateOrEditSalesWeeklyPlanItemDto()
                };
                getSalesWeeklyPlanItemForEditOutput.SalesWeeklyPlanItem.PlannedDate = DateTime.Now;
                getSalesWeeklyPlanItemForEditOutput.SalesWeeklyPlanItem.PlannedTime = DateTime.Now;
            }

            var viewModel = new CreateOrEditSalesWeeklyPlanItemModalViewModel()
            {
                SalesWeeklyPlanItem = getSalesWeeklyPlanItemForEditOutput.SalesWeeklyPlanItem,
                SalesVisitNotes = getSalesWeeklyPlanItemForEditOutput.SalesVisitNotes,
                SalesWeeklyPlanNotes = getSalesWeeklyPlanItemForEditOutput.SalesWeeklyPlanNotes,
                SalesCompanyName = getSalesWeeklyPlanItemForEditOutput.SalesCompanyName,
                SalesWeeklyPlanItemSalesVisitList = await _salesWeeklyPlanItemsAppService.GetAllSalesVisitForTableDropdown(),
                SalesWeeklyPlanItemSalesWeeklyPlanList = await _salesWeeklyPlanItemsAppService.GetAllSalesWeeklyPlanForTableDropdown(),
                SalesWeeklyPlanItemSalesCompanyList = await _salesWeeklyPlanItemsAppService.GetAllSalesCompanyForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}