using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ApplicationReminders;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class ApplicationRemindersController : GRCControllerBase
    {
        private readonly IApplicationRemindersAppService _applicationRemindersAppService;

        public ApplicationRemindersController(IApplicationRemindersAppService applicationRemindersAppService)
        {
            _applicationRemindersAppService = applicationRemindersAppService;
        }

        public ActionResult Index()
        {
            var model = new ApplicationRemindersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			public async Task<PartialViewResult> CreateOrEditModal(int? id, int? recordId, int? moduleId)
			{
				GetApplicationReminderForEditOutput getApplicationReminderForEditOutput;

				if (id.HasValue){
					getApplicationReminderForEditOutput = await _applicationRemindersAppService.GetApplicationReminderForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getApplicationReminderForEditOutput = new GetApplicationReminderForEditOutput{
						ApplicationReminder = new CreateOrEditApplicationReminderDto()
					};
				getApplicationReminderForEditOutput.ApplicationReminder.ReminderDate = DateTime.Now;

				// Pre-fill RecordId and ModuleId if provided
				if (recordId.HasValue)
					getApplicationReminderForEditOutput.ApplicationReminder.RecordId = recordId.Value;
				if (moduleId.HasValue)
					getApplicationReminderForEditOutput.ApplicationReminder.ModuleId = moduleId.Value;
				}

				var viewModel = new CreateOrEditApplicationReminderModalViewModel()
				{
					ApplicationReminder = getApplicationReminderForEditOutput.ApplicationReminder,
					TblTeamTeamName = getApplicationReminderForEditOutput.TblTeamTeamName,
					ApplicationReminderTblTeamList = await _applicationRemindersAppService.GetAllTblTeamForTableDropdown(),
					UserList = await _applicationRemindersAppService.UserListWithDepartment(),
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewApplicationReminderModal(int id)
        {
			var getApplicationReminderForViewDto = await _applicationRemindersAppService.GetApplicationReminderForView(id);

            var model = new ApplicationReminderViewModel()
            {
                ApplicationReminder = getApplicationReminderForViewDto.ApplicationReminder
                , TblTeamTeamName = getApplicationReminderForViewDto.TblTeamTeamName 

            };

            return PartialView("_ViewApplicationReminderModal", model);
        }


    }
}