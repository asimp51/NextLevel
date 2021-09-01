using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RCAProposedPersons;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RCAProposedPersons)]
    public class RCAProposedPersonsController : GRCControllerBase
    {
        private readonly IRCAProposedPersonsAppService _rcaProposedPersonsAppService;

        public RCAProposedPersonsController(IRCAProposedPersonsAppService rcaProposedPersonsAppService)
        {
            _rcaProposedPersonsAppService = rcaProposedPersonsAppService;
        }

        public ActionResult Index()
        {
            var model = new RCAProposedPersonsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RCAProposedPersons_Create, AppPermissions.Pages_RCAProposedPersons_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRCAProposedPersonForEditOutput getRCAProposedPersonForEditOutput;

				if (id.HasValue){
					getRCAProposedPersonForEditOutput = await _rcaProposedPersonsAppService.GetRCAProposedPersonForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRCAProposedPersonForEditOutput = new GetRCAProposedPersonForEditOutput{
						RCAProposedPerson = new CreateOrEditRCAProposedPersonDto()
					};
				}

				var viewModel = new CreateOrEditRCAProposedPersonViewModel()
				{
					RCAProposedPerson = getRCAProposedPersonForEditOutput.RCAProposedPerson,
					CorrectiveActionNCDescription = getRCAProposedPersonForEditOutput.CorrectiveActionNCDescription,
					UserName = getRCAProposedPersonForEditOutput.UserName,
					RCAProposedPersonCorrectiveActionList = await _rcaProposedPersonsAppService.GetAllCorrectiveActionForTableDropdown(),
					RCAProposedPersonUserList = await _rcaProposedPersonsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRCAProposedPerson(int id)
        {
			var getRCAProposedPersonForViewDto = await _rcaProposedPersonsAppService.GetRCAProposedPersonForView(id);

            var model = new RCAProposedPersonViewModel()
            {
                RCAProposedPerson = getRCAProposedPersonForViewDto.RCAProposedPerson
                , CorrectiveActionNCDescription = getRCAProposedPersonForViewDto.CorrectiveActionNCDescription 

                , UserName = getRCAProposedPersonForViewDto.UserName 

            };

            return View(model);
        }


    }
}