using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LinkedCorporateObjectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_LinkedCorporateObjectives)]
    public class LinkedCorporateObjectivesController : GRCControllerBase
    {
        private readonly ILinkedCorporateObjectivesAppService _linkedCorporateObjectivesAppService;

        public LinkedCorporateObjectivesController(ILinkedCorporateObjectivesAppService linkedCorporateObjectivesAppService)
        {
            _linkedCorporateObjectivesAppService = linkedCorporateObjectivesAppService;
        }

        public ActionResult Index()
        {
            var model = new LinkedCorporateObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_LinkedCorporateObjectives_Create, AppPermissions.Pages_LinkedCorporateObjectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLinkedCorporateObjectiveForEditOutput getLinkedCorporateObjectiveForEditOutput;

				if (id.HasValue){
					getLinkedCorporateObjectiveForEditOutput = await _linkedCorporateObjectivesAppService.GetLinkedCorporateObjectiveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLinkedCorporateObjectiveForEditOutput = new GetLinkedCorporateObjectiveForEditOutput{
						LinkedCorporateObjective = new CreateOrEditLinkedCorporateObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditLinkedCorporateObjectiveViewModel()
				{
					LinkedCorporateObjective = getLinkedCorporateObjectiveForEditOutput.LinkedCorporateObjective,
					ObjectiveDescription = getLinkedCorporateObjectiveForEditOutput.ObjectiveDescription,
					CorporateObjectiveObjective = getLinkedCorporateObjectiveForEditOutput.CorporateObjectiveObjective,
					LinkedCorporateObjectiveObjectiveList = await _linkedCorporateObjectivesAppService.GetAllObjectiveForTableDropdown(),
					LinkedCorporateObjectiveCorporateObjectiveList = await _linkedCorporateObjectivesAppService.GetAllCorporateObjectiveForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLinkedCorporateObjective(int id)
        {
			var getLinkedCorporateObjectiveForViewDto = await _linkedCorporateObjectivesAppService.GetLinkedCorporateObjectiveForView(id);

            var model = new LinkedCorporateObjectiveViewModel()
            {
                LinkedCorporateObjective = getLinkedCorporateObjectiveForViewDto.LinkedCorporateObjective
                , ObjectiveDescription = getLinkedCorporateObjectiveForViewDto.ObjectiveDescription 

                , CorporateObjectiveObjective = getLinkedCorporateObjectiveForViewDto.CorporateObjectiveObjective 

            };

            return View(model);
        }


    }
}