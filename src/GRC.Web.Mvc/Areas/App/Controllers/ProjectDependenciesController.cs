using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectDependencies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectDependencies)]
    public class ProjectDependenciesController : GRCControllerBase
    {
        private readonly IProjectDependenciesAppService _projectDependenciesAppService;

        public ProjectDependenciesController(IProjectDependenciesAppService projectDependenciesAppService)
        {
            _projectDependenciesAppService = projectDependenciesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectDependenciesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectDependencies_Create, AppPermissions.Pages_ProjectDependencies_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectDependencyForEditOutput getProjectDependencyForEditOutput;

				if (id.HasValue){
					getProjectDependencyForEditOutput = await _projectDependenciesAppService.GetProjectDependencyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectDependencyForEditOutput = new GetProjectDependencyForEditOutput{
						ProjectDependency = new CreateOrEditProjectDependencyDto()
					};
				}

				var viewModel = new CreateOrEditProjectDependencyModalViewModel()
				{
					ProjectDependency = getProjectDependencyForEditOutput.ProjectDependency,
					ProjectName = getProjectDependencyForEditOutput.ProjectName,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectDependencyModal(int id)
        {
			var getProjectDependencyForViewDto = await _projectDependenciesAppService.GetProjectDependencyForView(id);

            var model = new ProjectDependencyViewModel()
            {
                ProjectDependency = getProjectDependencyForViewDto.ProjectDependency
                , ProjectName = getProjectDependencyForViewDto.ProjectName 

            };

            return PartialView("_ViewProjectDependencyModal", model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ProjectDependencies_Create, AppPermissions.Pages_ProjectDependencies_Edit)]
        public PartialViewResult ProjectLookupTableModal(int? id, string displayName)
        {
            var viewModel = new ProjectDependencyProjectLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_ProjectDependencyProjectLookupTableModal", viewModel);
        }

    }
}