using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesReminders;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesReminders)]
    public class SalesRemindersController : GRCControllerBase
    {
        private readonly ISalesRemindersAppService _salesRemindersAppService;

        public SalesRemindersController(ISalesRemindersAppService salesRemindersAppService)
        {
            _salesRemindersAppService = salesRemindersAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesRemindersViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesReminders_Create, AppPermissions.Pages_SalesReminders_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? salesVisitId, int? salesCompanyId, int? salesWeeklyPlanId)
        {
            GetSalesReminderForEditOutput getSalesReminderForEditOutput;

            if (id.HasValue)
            {
                getSalesReminderForEditOutput = await _salesRemindersAppService.GetSalesReminderForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesReminderForEditOutput = new GetSalesReminderForEditOutput
                {
                    SalesReminder = new CreateOrEditSalesReminderDto()
                };
                getSalesReminderForEditOutput.SalesReminder.ReminderDate = DateTime.Now;

                // Pre-fill from context params
                if (salesVisitId.HasValue)
                    getSalesReminderForEditOutput.SalesReminder.SalesVisitId = salesVisitId.Value;
                if (salesCompanyId.HasValue)
                    getSalesReminderForEditOutput.SalesReminder.SalesCompanyId = salesCompanyId.Value;
                if (salesWeeklyPlanId.HasValue)
                    getSalesReminderForEditOutput.SalesReminder.SalesWeeklyPlanId = salesWeeklyPlanId.Value;
            }

            // Resolve company name for context bar
            var companyName = getSalesReminderForEditOutput.SalesCompanyName;
            if (string.IsNullOrEmpty(companyName) && getSalesReminderForEditOutput.SalesReminder.SalesCompanyId.HasValue)
            {
                var companyList = await _salesRemindersAppService.GetAllSalesCompanyForTableDropdown();
                var match = companyList.Find(c => c.Id == getSalesReminderForEditOutput.SalesReminder.SalesCompanyId.Value);
                companyName = match?.DisplayName;
            }

            var viewModel = new CreateOrEditSalesReminderModalViewModel()
            {
                SalesReminder = getSalesReminderForEditOutput.SalesReminder,
                SalesCompanyName = companyName ?? "",
                IsEditMode = id.HasValue
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}