using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Projects;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Projects)]
    public class ProjectsController : GRCControllerBase
    {
        private readonly IProjectsAppService _projectsAppService;

        public ProjectsController(IProjectsAppService projectsAppService)
        {
            _projectsAppService = projectsAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Projects_Create, AppPermissions.Pages_Projects_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectForEditOutput getProjectForEditOutput;

				if (id.HasValue){
					getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectForEditOutput = new GetProjectForEditOutput{
						Project = new CreateOrEditProjectDto()
					};
				getProjectForEditOutput.Project.Startdate = DateTime.Now;
				getProjectForEditOutput.Project.Enddate = DateTime.Now;
				}

				var viewModel = new CreateOrEditProjectModalViewModel()
				{
					Project = getProjectForEditOutput.Project,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectModal(int id)
        {
			var getProjectForViewDto = await _projectsAppService.GetProjectForView(id);

            var model = new ProjectViewModel()
            {
                Project = getProjectForViewDto.Project
            };

            return PartialView("_ViewProjectModal", model);
        }


    }
}