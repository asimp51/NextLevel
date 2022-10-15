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
using System.Collections.Generic;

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
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? type,int? parentId)
			{
				GetProjectForEditOutput getProjectForEditOutput;
			if (type == 1)
			{
				if (id.HasValue)
				{
					getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });

				}
				else
				{
					getProjectForEditOutput = new GetProjectForEditOutput
					{
						Project = new CreateOrEditProjectDto()
					};
					getProjectForEditOutput.Project.Startdate = DateTime.Now;
					getProjectForEditOutput.Project.Enddate = DateTime.Now;
					getProjectForEditOutput.Project.Type = type;

				}
			}
            else
            {
				if (id.HasValue)
				{
					getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });

				}
				else
				{
					getProjectForEditOutput = new GetProjectForEditOutput
					{
						Project = new CreateOrEditProjectDto()
					};
					getProjectForEditOutput.Project.Startdate = DateTime.Now;
					getProjectForEditOutput.Project.Enddate = DateTime.Now;
					getProjectForEditOutput.Project.Type = type;
					getProjectForEditOutput.Project.ParentId = parentId;

				}
				


			}
			var viewModel = new CreateOrEditProjectModalViewModel()
				{
					Project = getProjectForEditOutput.Project,
                    ProjectUserList = await _projectsAppService.UserListWithDepartment(),
				    SelectedAssigneesId = await _projectsAppService.GetSelectedUser(parentId),

                };

				return PartialView("_CreateOrEditModal", viewModel);
			}


		public async Task<PartialViewResult> WorkManagement(int? id)
		{
			GetProjectForEditOutput getProjectForEditOutput;

			if (id.HasValue)
			{
				getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getProjectForEditOutput = new GetProjectForEditOutput
				{
					Project = new CreateOrEditProjectDto()
				};
				getProjectForEditOutput.Project.Startdate = DateTime.Now;
				getProjectForEditOutput.Project.Enddate = DateTime.Now;
			}

			var viewModel = new CreateOrEditProjectModalViewModel()
			{
				Project = getProjectForEditOutput.Project,
				ProjectUserList = await _projectsAppService.UserListWithDepartment(),

			};

			return PartialView("_WorkManagement", viewModel);
		}




		[HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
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