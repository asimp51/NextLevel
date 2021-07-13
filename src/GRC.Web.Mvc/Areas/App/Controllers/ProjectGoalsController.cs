//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ProjectGoals;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Improvement;
//using GRC.Improvement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ProjectGoals)]
//    public class ProjectGoalsController : GRCControllerBase
//    {
//        private readonly IProjectGoalsAppService _projectGoalsAppService;

//        public ProjectGoalsController(IProjectGoalsAppService projectGoalsAppService)
//        {
//            _projectGoalsAppService = projectGoalsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ProjectGoalsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_ProjectGoals_Create, AppPermissions.Pages_ProjectGoals_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetProjectGoalForEditOutput getProjectGoalForEditOutput;

//				if (id.HasValue){
//					getProjectGoalForEditOutput = await _projectGoalsAppService.GetProjectGoalForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getProjectGoalForEditOutput = new GetProjectGoalForEditOutput{
//						ProjectGoal = new CreateOrEditProjectGoalDto()
//					};
//				}

//				var viewModel = new CreateOrEditProjectGoalViewModel()
//				{
//					ProjectGoal = getProjectGoalForEditOutput.ProjectGoal,
//					ImprovementProjectTitle = getProjectGoalForEditOutput.ImprovementProjectTitle,
//					GoalName = getProjectGoalForEditOutput.GoalName,
//					ProjectGoalImprovementProjectList = await _projectGoalsAppService.GetAllImprovementProjectForTableDropdown(),
//					ProjectGoalGoalList = await _projectGoalsAppService.GetAllGoalForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewProjectGoal(int id)
//        {
//			var getProjectGoalForViewDto = await _projectGoalsAppService.GetProjectGoalForView(id);

//            var model = new ProjectGoalViewModel()
//            {
//                ProjectGoal = getProjectGoalForViewDto.ProjectGoal
//                , ImprovementProjectTitle = getProjectGoalForViewDto.ImprovementProjectTitle 

//                , GoalName = getProjectGoalForViewDto.GoalName 

//            };

//            return View(model);
//        }


//    }
//}