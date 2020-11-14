using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesController : GRCControllerBase
    {
        private readonly IObjectivesAppService _objectivesAppService;

        public ObjectivesController(IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
        }

        public ActionResult Index()
        {
            var model = new ObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetObjectiveForEditOutput getObjectiveForEditOutput;

				if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getObjectiveForEditOutput = new GetObjectiveForEditOutput{
						Objective = new CreateOrEditObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditObjectiveViewModel()
				{
					Objective = getObjectiveForEditOutput.Objective,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewObjective(int id)
        {
			var getObjectiveForViewDto = await _objectivesAppService.GetObjectiveForView(id);

            var model = new ObjectiveViewModel()
            {
                Objective = getObjectiveForViewDto.Objective
            };

            return View(model);
        }


    }
}