//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ProjectBudgets;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Improvement;
//using GRC.Improvement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ProjectBudgets)]
//    public class ProjectBudgetsController : GRCControllerBase
//    {
//        private readonly IProjectBudgetsAppService _projectBudgetsAppService;

//        public ProjectBudgetsController(IProjectBudgetsAppService projectBudgetsAppService)
//        {
//            _projectBudgetsAppService = projectBudgetsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ProjectBudgetsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_ProjectBudgets_Create, AppPermissions.Pages_ProjectBudgets_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetProjectBudgetForEditOutput getProjectBudgetForEditOutput;

//				if (id.HasValue){
//					getProjectBudgetForEditOutput = await _projectBudgetsAppService.GetProjectBudgetForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getProjectBudgetForEditOutput = new GetProjectBudgetForEditOutput{
//						ProjectBudget = new CreateOrEditProjectBudgetDto()
//					};
//				}

//				var viewModel = new CreateOrEditProjectBudgetViewModel()
//				{
//					ProjectBudget = getProjectBudgetForEditOutput.ProjectBudget,
//					ImprovementProjectTitle = getProjectBudgetForEditOutput.ImprovementProjectTitle,
//					ProjectBudgetImprovementProjectList = await _projectBudgetsAppService.GetAllImprovementProjectForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewProjectBudget(int id)
//        {
//			var getProjectBudgetForViewDto = await _projectBudgetsAppService.GetProjectBudgetForView(id);

//            var model = new ProjectBudgetViewModel()
//            {
//                ProjectBudget = getProjectBudgetForViewDto.ProjectBudget
//                , ImprovementProjectTitle = getProjectBudgetForViewDto.ImprovementProjectTitle 

//            };

//            return View(model);
//        }


//    }
//}