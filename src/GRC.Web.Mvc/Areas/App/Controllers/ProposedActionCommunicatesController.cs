using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProposedActionCommunicates;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProposedActionCommunicates)]
    public class ProposedActionCommunicatesController : GRCControllerBase
    {
        private readonly IProposedActionCommunicatesAppService _proposedActionCommunicatesAppService;

        public ProposedActionCommunicatesController(IProposedActionCommunicatesAppService proposedActionCommunicatesAppService)
        {
            _proposedActionCommunicatesAppService = proposedActionCommunicatesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProposedActionCommunicatesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ProposedActionCommunicates_Create, AppPermissions.Pages_ProposedActionCommunicates_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetProposedActionCommunicateForEditOutput getProposedActionCommunicateForEditOutput;

				if (id.HasValue){
					getProposedActionCommunicateForEditOutput = await _proposedActionCommunicatesAppService.GetProposedActionCommunicateForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProposedActionCommunicateForEditOutput = new GetProposedActionCommunicateForEditOutput{
						ProposedActionCommunicate = new CreateOrEditProposedActionCommunicateDto()
					};
				}

				var viewModel = new CreateOrEditProposedActionCommunicateViewModel()
				{
					ProposedActionCommunicate = getProposedActionCommunicateForEditOutput.ProposedActionCommunicate,
					CorrectiveActionNCDescription = getProposedActionCommunicateForEditOutput.CorrectiveActionNCDescription,
					UserName = getProposedActionCommunicateForEditOutput.UserName,
					ProposedActionCommunicateCorrectiveActionList = await _proposedActionCommunicatesAppService.GetAllCorrectiveActionForTableDropdown(),
					ProposedActionCommunicateUserList = await _proposedActionCommunicatesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewProposedActionCommunicate(int id)
        {
			var getProposedActionCommunicateForViewDto = await _proposedActionCommunicatesAppService.GetProposedActionCommunicateForView(id);

            var model = new ProposedActionCommunicateViewModel()
            {
                ProposedActionCommunicate = getProposedActionCommunicateForViewDto.ProposedActionCommunicate
                , CorrectiveActionNCDescription = getProposedActionCommunicateForViewDto.CorrectiveActionNCDescription 

                , UserName = getProposedActionCommunicateForViewDto.UserName 

            };

            return View(model);
        }


    }
}