using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorrectiveActions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions)]
    public class CorrectiveActionsController : GRCControllerBase
    {
        private readonly ICorrectiveActionsAppService _correctiveActionsAppService;
		private readonly IProposedActionCommunicatesAppService _proposedActionCommunicatesAppService;
		private readonly IRCAProposedPersonsAppService _rcaProposedPersonsAppService;

		public CorrectiveActionsController(IRCAProposedPersonsAppService rcaProposedPersonsAppService,IProposedActionCommunicatesAppService proposedActionCommunicatesAppService,ICorrectiveActionsAppService correctiveActionsAppService)
        {
            _correctiveActionsAppService = correctiveActionsAppService;
			_proposedActionCommunicatesAppService = proposedActionCommunicatesAppService;
			_rcaProposedPersonsAppService = rcaProposedPersonsAppService;

		}

        public ActionResult Index()
        {
            var model = new CorrectiveActionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{

			var model = new CorrectiveActionsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions_Create, AppPermissions.Pages_CorrectiveActions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCorrectiveActionForEditOutput getCorrectiveActionForEditOutput;

				if (id.HasValue){
					getCorrectiveActionForEditOutput = await _correctiveActionsAppService.GetCorrectiveActionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCorrectiveActionForEditOutput = new GetCorrectiveActionForEditOutput{
						CorrectiveAction = new CreateOrEditCorrectiveActionDto()
					};
				getCorrectiveActionForEditOutput.CorrectiveAction.ProductionDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.DateOfService = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.DateofProduct = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionVerificationDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.InvestigationDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApproveDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerificationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionImplementationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.RCADate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditCorrectiveActionViewModel()
				{
					CorrectiveAction = getCorrectiveActionForEditOutput.CorrectiveAction,
					NCSourceName = getCorrectiveActionForEditOutput.NCSourceName,
					InternalAuditScheduleAuditPurpose = getCorrectiveActionForEditOutput.InternalAuditScheduleAuditPurpose,
					OrganizationUnitDisplayName = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName,
					DocumentManagementDocumentName = getCorrectiveActionForEditOutput.DocumentManagementDocumentName,
					OrganizationUnitDisplayName2 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName2,
					UserName = getCorrectiveActionForEditOutput.UserName,
					OrganizationUnitDisplayName3 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName3,
					UserName2 = getCorrectiveActionForEditOutput.UserName2,
					UserName3 = getCorrectiveActionForEditOutput.UserName3,
					UserName4 = getCorrectiveActionForEditOutput.UserName4,
					UserName5 = getCorrectiveActionForEditOutput.UserName5,
					UserName6 = getCorrectiveActionForEditOutput.UserName6,
					UserName7 = getCorrectiveActionForEditOutput.UserName7,
					UserName8 = getCorrectiveActionForEditOutput.UserName8,
					UserName9 = getCorrectiveActionForEditOutput.UserName9,
					UserName10 = getCorrectiveActionForEditOutput.UserName10,
					UserName11 = getCorrectiveActionForEditOutput.UserName11,
					UserName12 = getCorrectiveActionForEditOutput.UserName12,
					UserName13 = getCorrectiveActionForEditOutput.UserName13,
					UserName14 = getCorrectiveActionForEditOutput.UserName14,
					OrganizationUnitDisplayName4 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName4,
					CorrectiveActionNCSourceList = await _correctiveActionsAppService.GetAllNCSourceForTableDropdown(),
					CorrectiveActionInternalAuditScheduleList = await _correctiveActionsAppService.GetAllInternalAuditScheduleForTableDropdown(),
					CorrectiveActionOrganizationUnitList = await _correctiveActionsAppService.GetAllOrganizationUnitForTableDropdown(),
					CorrectiveActionDocumentManagementList = await _correctiveActionsAppService.GetAllDocumentManagementForTableDropdown(),
					CorrectiveActionUserList = await _correctiveActionsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewCorrectiveAction(int id)
        {
			var getCorrectiveActionForViewDto = await _correctiveActionsAppService.GetCorrectiveActionForView(id);

            var model = new CorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForViewDto.CorrectiveAction
                , NCSourceName = getCorrectiveActionForViewDto.NCSourceName 

                , InternalAuditScheduleAuditPurpose = getCorrectiveActionForViewDto.InternalAuditScheduleAuditPurpose 

                , OrganizationUnitDisplayName = getCorrectiveActionForViewDto.OrganizationUnitDisplayName 

                , DocumentManagementDocumentName = getCorrectiveActionForViewDto.DocumentManagementDocumentName 

                , OrganizationUnitDisplayName2 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName2 

                , UserName = getCorrectiveActionForViewDto.UserName 

                , OrganizationUnitDisplayName3 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName3 

                , UserName2 = getCorrectiveActionForViewDto.UserName2 

                , UserName3 = getCorrectiveActionForViewDto.UserName3 

                , UserName4 = getCorrectiveActionForViewDto.UserName4 

                , UserName5 = getCorrectiveActionForViewDto.UserName5 

                , UserName6 = getCorrectiveActionForViewDto.UserName6 

                , UserName7 = getCorrectiveActionForViewDto.UserName7 

                , UserName8 = getCorrectiveActionForViewDto.UserName8 

                , UserName9 = getCorrectiveActionForViewDto.UserName9 

                , UserName10 = getCorrectiveActionForViewDto.UserName10 

                , UserName11 = getCorrectiveActionForViewDto.UserName11 

                , UserName12 = getCorrectiveActionForViewDto.UserName12 

                , UserName13 = getCorrectiveActionForViewDto.UserName13 

                , UserName14 = getCorrectiveActionForViewDto.UserName14 

                , OrganizationUnitDisplayName4 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName4 

            };

            return View(model);
        }


    }
}