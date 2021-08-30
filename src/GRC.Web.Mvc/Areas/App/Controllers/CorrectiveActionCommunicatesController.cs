using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorrectiveActionCommunicates;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates)]
    public class CorrectiveActionCommunicatesController : GRCControllerBase
    {
        private readonly ICorrectiveActionCommunicatesAppService _correctiveActionCommunicatesAppService;

        public CorrectiveActionCommunicatesController(ICorrectiveActionCommunicatesAppService correctiveActionCommunicatesAppService)
        {
            _correctiveActionCommunicatesAppService = correctiveActionCommunicatesAppService;
        }

        public ActionResult Index()
        {
            var model = new CorrectiveActionCommunicatesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates_Create, AppPermissions.Pages_CorrectiveActionCommunicates_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCorrectiveActionCommunicateForEditOutput getCorrectiveActionCommunicateForEditOutput;

				if (id.HasValue){
					getCorrectiveActionCommunicateForEditOutput = await _correctiveActionCommunicatesAppService.GetCorrectiveActionCommunicateForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCorrectiveActionCommunicateForEditOutput = new GetCorrectiveActionCommunicateForEditOutput{
						CorrectiveActionCommunicate = new CreateOrEditCorrectiveActionCommunicateDto()
					};
				}

				var viewModel = new CreateOrEditCorrectiveActionCommunicateViewModel()
				{
					CorrectiveActionCommunicate = getCorrectiveActionCommunicateForEditOutput.CorrectiveActionCommunicate,
					UserName = getCorrectiveActionCommunicateForEditOutput.UserName,
					CorrectiveActionNCDescription = getCorrectiveActionCommunicateForEditOutput.CorrectiveActionNCDescription,
					CorrectiveActionCommunicateUserList = await _correctiveActionCommunicatesAppService.GetAllUserForTableDropdown(),
					CorrectiveActionCommunicateCorrectiveActionList = await _correctiveActionCommunicatesAppService.GetAllCorrectiveActionForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewCorrectiveActionCommunicate(int id)
        {
			var getCorrectiveActionCommunicateForViewDto = await _correctiveActionCommunicatesAppService.GetCorrectiveActionCommunicateForView(id);

            var model = new CorrectiveActionCommunicateViewModel()
            {
                CorrectiveActionCommunicate = getCorrectiveActionCommunicateForViewDto.CorrectiveActionCommunicate
                , UserName = getCorrectiveActionCommunicateForViewDto.UserName 

                , CorrectiveActionNCDescription = getCorrectiveActionCommunicateForViewDto.CorrectiveActionNCDescription 

            };

            return View(model);
        }


    }
}