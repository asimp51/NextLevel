using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementReviewParticipants;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviewParticipants)]
    public class ManagementReviewParticipantsController : GRCControllerBase
    {
        private readonly IManagementReviewParticipantsAppService _managementReviewParticipantsAppService;

        public ManagementReviewParticipantsController(IManagementReviewParticipantsAppService managementReviewParticipantsAppService)
        {
            _managementReviewParticipantsAppService = managementReviewParticipantsAppService;
        }

        public ActionResult Index()
        {
            var model = new ManagementReviewParticipantsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviewParticipants_Create, AppPermissions.Pages_ManagementReviewParticipants_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetManagementReviewParticipantForEditOutput getManagementReviewParticipantForEditOutput;

				if (id.HasValue){
					getManagementReviewParticipantForEditOutput = await _managementReviewParticipantsAppService.GetManagementReviewParticipantForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getManagementReviewParticipantForEditOutput = new GetManagementReviewParticipantForEditOutput{
						ManagementReviewParticipant = new CreateOrEditManagementReviewParticipantDto()
					};
				}

				var viewModel = new CreateOrEditManagementReviewParticipantModalViewModel()
				{
					ManagementReviewParticipant = getManagementReviewParticipantForEditOutput.ManagementReviewParticipant,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewManagementReviewParticipantModal(int id)
        {
			var getManagementReviewParticipantForViewDto = await _managementReviewParticipantsAppService.GetManagementReviewParticipantForView(id);

            var model = new ManagementReviewParticipantViewModel()
            {
                ManagementReviewParticipant = getManagementReviewParticipantForViewDto.ManagementReviewParticipant
            };

            return PartialView("_ViewManagementReviewParticipantModal", model);
        }


    }
}