using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AuditFindings;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AuditFindings)]
    public class AuditFindingsController : GRCControllerBase
    {
        private readonly IAuditFindingsAppService _auditFindingsAppService;

        public AuditFindingsController(IAuditFindingsAppService auditFindingsAppService)
        {
            _auditFindingsAppService = auditFindingsAppService;
        }

        public ActionResult Index()
        {
            var model = new AuditFindingsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_AuditFindings_Create, AppPermissions.Pages_AuditFindings_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetAuditFindingForEditOutput getAuditFindingForEditOutput;

				if (id.HasValue){
					getAuditFindingForEditOutput = await _auditFindingsAppService.GetAuditFindingForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAuditFindingForEditOutput = new GetAuditFindingForEditOutput{
						AuditFinding = new CreateOrEditAuditFindingDto()
					};
				}

				var viewModel = new CreateOrEditAuditFindingModalViewModel()
				{
					AuditFinding = getAuditFindingForEditOutput.AuditFinding,
					ChecklistQuestionQuestion = getAuditFindingForEditOutput.ChecklistQuestionQuestion,
					InternalAuditScheduleAuditPurpose = getAuditFindingForEditOutput.InternalAuditScheduleAuditPurpose,
					AuditFindingChecklistQuestionList = await _auditFindingsAppService.GetAllChecklistQuestionForTableDropdown(),
					AuditFindingInternalAuditScheduleList = await _auditFindingsAppService.GetAllInternalAuditScheduleForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewAuditFindingModal(int id)
        {
			var getAuditFindingForViewDto = await _auditFindingsAppService.GetAuditFindingForView(id);

            var model = new AuditFindingViewModel()
            {
                AuditFinding = getAuditFindingForViewDto.AuditFinding
                , ChecklistQuestionQuestion = getAuditFindingForViewDto.ChecklistQuestionQuestion 

                , InternalAuditScheduleAuditPurpose = getAuditFindingForViewDto.InternalAuditScheduleAuditPurpose 

            };

            return PartialView("_ViewAuditFindingModal", model);
        }


    }
}