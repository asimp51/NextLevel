using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LinkedObjectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_LinkedObjectives)]
    public class LinkedObjectivesController : GRCControllerBase
    {
        private readonly ILinkedObjectivesAppService _linkedObjectivesAppService;

        public LinkedObjectivesController(ILinkedObjectivesAppService linkedObjectivesAppService)
        {
            _linkedObjectivesAppService = linkedObjectivesAppService;
        }

        public ActionResult Index()
        {
            var model = new LinkedObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_LinkedObjectives_Create, AppPermissions.Pages_LinkedObjectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLinkedObjectiveForEditOutput getLinkedObjectiveForEditOutput;

				if (id.HasValue){
					getLinkedObjectiveForEditOutput = await _linkedObjectivesAppService.GetLinkedObjectiveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLinkedObjectiveForEditOutput = new GetLinkedObjectiveForEditOutput{
						LinkedObjective = new CreateOrEditLinkedObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditLinkedObjectiveViewModel()
				{
					LinkedObjective = getLinkedObjectiveForEditOutput.LinkedObjective,
					ObjectiveDescription = getLinkedObjectiveForEditOutput.ObjectiveDescription,
					LinkedObjectiveObjectiveList = await _linkedObjectivesAppService.GetAllObjectiveForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLinkedObjective(int id)
        {
			var getLinkedObjectiveForViewDto = await _linkedObjectivesAppService.GetLinkedObjectiveForView(id);

            var model = new LinkedObjectiveViewModel()
            {
                LinkedObjective = getLinkedObjectiveForViewDto.LinkedObjective
                , ObjectiveDescription = getLinkedObjectiveForViewDto.ObjectiveDescription 

            };

            return View(model);
        }


    }
}