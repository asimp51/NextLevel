using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RCAProposeds;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RCAProposeds)]
    public class RCAProposedsController : GRCControllerBase
    {
        private readonly IRCAProposedsAppService _rcaProposedsAppService;

        public RCAProposedsController(IRCAProposedsAppService rcaProposedsAppService)
        {
            _rcaProposedsAppService = rcaProposedsAppService;
        }

        public ActionResult Index()
        {
            var model = new RCAProposedsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RCAProposeds_Create, AppPermissions.Pages_RCAProposeds_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRCAProposedForEditOutput getRCAProposedForEditOutput;

				if (id.HasValue){
					getRCAProposedForEditOutput = await _rcaProposedsAppService.GetRCAProposedForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRCAProposedForEditOutput = new GetRCAProposedForEditOutput{
						RCAProposed = new CreateOrEditRCAProposedDto()
					};
				}

				var viewModel = new CreateOrEditRCAProposedViewModel()
				{
					RCAProposed = getRCAProposedForEditOutput.RCAProposed,
					CorrectiveActionNCDescription = getRCAProposedForEditOutput.CorrectiveActionNCDescription,
					UserName = getRCAProposedForEditOutput.UserName,
					RCAProposedCorrectiveActionList = await _rcaProposedsAppService.GetAllCorrectiveActionForTableDropdown(),
					RCAProposedUserList = await _rcaProposedsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRCAProposed(int id)
        {
			var getRCAProposedForViewDto = await _rcaProposedsAppService.GetRCAProposedForView(id);

            var model = new RCAProposedViewModel()
            {
                RCAProposed = getRCAProposedForViewDto.RCAProposed
                , CorrectiveActionNCDescription = getRCAProposedForViewDto.CorrectiveActionNCDescription 

                , UserName = getRCAProposedForViewDto.UserName 

            };

            return View(model);
        }


    }
}