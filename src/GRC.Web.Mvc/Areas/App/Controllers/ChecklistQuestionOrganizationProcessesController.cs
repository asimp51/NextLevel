using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistQuestionOrganizationProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses)]
    public class ChecklistQuestionOrganizationProcessesController : GRCControllerBase
    {
        private readonly IChecklistQuestionOrganizationProcessesAppService _checklistQuestionOrganizationProcessesAppService;

        public ChecklistQuestionOrganizationProcessesController(IChecklistQuestionOrganizationProcessesAppService checklistQuestionOrganizationProcessesAppService)
        {
            _checklistQuestionOrganizationProcessesAppService = checklistQuestionOrganizationProcessesAppService;
        }

        public ActionResult Index()
        {
            var model = new ChecklistQuestionOrganizationProcessesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Create, AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetChecklistQuestionOrganizationProcessForEditOutput getChecklistQuestionOrganizationProcessForEditOutput;

				if (id.HasValue){
					getChecklistQuestionOrganizationProcessForEditOutput = await _checklistQuestionOrganizationProcessesAppService.GetChecklistQuestionOrganizationProcessForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getChecklistQuestionOrganizationProcessForEditOutput = new GetChecklistQuestionOrganizationProcessForEditOutput{
						ChecklistQuestionOrganizationProcess = new CreateOrEditChecklistQuestionOrganizationProcessDto()
					};
				}

				var viewModel = new CreateOrEditChecklistQuestionOrganizationProcessModalViewModel()
				{
					ChecklistQuestionOrganizationProcess = getChecklistQuestionOrganizationProcessForEditOutput.ChecklistQuestionOrganizationProcess,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewChecklistQuestionOrganizationProcessModal(int id)
        {
			var getChecklistQuestionOrganizationProcessForViewDto = await _checklistQuestionOrganizationProcessesAppService.GetChecklistQuestionOrganizationProcessForView(id);

            var model = new ChecklistQuestionOrganizationProcessViewModel()
            {
                ChecklistQuestionOrganizationProcess = getChecklistQuestionOrganizationProcessForViewDto.ChecklistQuestionOrganizationProcess
            };

            return PartialView("_ViewChecklistQuestionOrganizationProcessModal", model);
        }


    }
}