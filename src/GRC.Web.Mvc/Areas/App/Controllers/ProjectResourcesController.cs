//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ProjectResources;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Improvement;
//using GRC.Improvement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ProjectResources)]
//    public class ProjectResourcesController : GRCControllerBase
//    {
//        private readonly IProjectResourcesAppService _projectResourcesAppService;

//        public ProjectResourcesController(IProjectResourcesAppService projectResourcesAppService)
//        {
//            _projectResourcesAppService = projectResourcesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ProjectResourcesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_ProjectResources_Create, AppPermissions.Pages_ProjectResources_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetProjectResourceForEditOutput getProjectResourceForEditOutput;

//				if (id.HasValue){
//					getProjectResourceForEditOutput = await _projectResourcesAppService.GetProjectResourceForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getProjectResourceForEditOutput = new GetProjectResourceForEditOutput{
//						ProjectResource = new CreateOrEditProjectResourceDto()
//					};
//				}

//				var viewModel = new CreateOrEditProjectResourceViewModel()
//				{
//					ProjectResource = getProjectResourceForEditOutput.ProjectResource,
//					ImprovementProjectTitle = getProjectResourceForEditOutput.ImprovementProjectTitle,
//					RequiredResouseTitle = getProjectResourceForEditOutput.RequiredResouseTitle,
//					ProjectResourceImprovementProjectList = await _projectResourcesAppService.GetAllImprovementProjectForTableDropdown(),
//					ProjectResourceRequiredResouseList = await _projectResourcesAppService.GetAllRequiredResouseForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewProjectResource(int id)
//        {
//			var getProjectResourceForViewDto = await _projectResourcesAppService.GetProjectResourceForView(id);

//            var model = new ProjectResourceViewModel()
//            {
//                ProjectResource = getProjectResourceForViewDto.ProjectResource
//                , ImprovementProjectTitle = getProjectResourceForViewDto.ImprovementProjectTitle 

//                , RequiredResouseTitle = getProjectResourceForViewDto.RequiredResouseTitle 

//            };

//            return View(model);
//        }


//    }
//}