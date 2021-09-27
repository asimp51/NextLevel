using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Goals;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Goals)]
    public class GoalsController : GRCControllerBase
    {
        private readonly IGoalsAppService _goalsAppService;

        public GoalsController(IGoalsAppService goalsAppService)
        {
            _goalsAppService = goalsAppService;
        }

        public ActionResult Index()
        {
            var model = new GoalsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Goals_Create, AppPermissions.Pages_Goals_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetGoalForEditOutput getGoalForEditOutput;

				if (id.HasValue){
					getGoalForEditOutput = await _goalsAppService.GetGoalForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getGoalForEditOutput = new GetGoalForEditOutput{
						Goal = new CreateOrEditGoalDto()
					};
				}

				var viewModel = new CreateOrEditGoalModalViewModel()
				{
					Goal = getGoalForEditOutput.Goal,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewGoalModal(int id)
        {
			var getGoalForViewDto = await _goalsAppService.GetGoalForView(id);

            var model = new GoalViewModel()
            {
                Goal = getGoalForViewDto.Goal
            };

            return PartialView("_ViewGoalModal", model);
        }


    }
}