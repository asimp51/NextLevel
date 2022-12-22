using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectFileWorkflows;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectFileWorkflows)]
    public class ProjectFileWorkflowsController : GRCControllerBase
    {
        private readonly IProjectFileWorkflowsAppService _projectFileWorkflowsAppService;

        public ProjectFileWorkflowsController(IProjectFileWorkflowsAppService projectFileWorkflowsAppService)
        {
            _projectFileWorkflowsAppService = projectFileWorkflowsAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectFileWorkflowsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectFileWorkflows_Create, AppPermissions.Pages_ProjectFileWorkflows_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectFileWorkflowForEditOutput getProjectFileWorkflowForEditOutput;

				if (id.HasValue){
					getProjectFileWorkflowForEditOutput = await _projectFileWorkflowsAppService.GetProjectFileWorkflowForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectFileWorkflowForEditOutput = new GetProjectFileWorkflowForEditOutput{
						ProjectFileWorkflow = new CreateOrEditProjectFileWorkflowDto()
					};
				}

				var viewModel = new CreateOrEditProjectFileWorkflowModalViewModel()
				{
					ProjectFileWorkflow = getProjectFileWorkflowForEditOutput.ProjectFileWorkflow,
					UserName = getProjectFileWorkflowForEditOutput.UserName,
					ProjectFileFileName = getProjectFileWorkflowForEditOutput.ProjectFileFileName,
					ProjectFileWorkflowUserList = await _projectFileWorkflowsAppService.GetAllUserForTableDropdown(),
					ProjectFileWorkflowProjectFileList = await _projectFileWorkflowsAppService.GetAllProjectFileForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectFileWorkflowModal(int id)
        {
			var getProjectFileWorkflowForViewDto = await _projectFileWorkflowsAppService.GetProjectFileWorkflowForView(id);

            var model = new ProjectFileWorkflowViewModel()
            {
                ProjectFileWorkflow = getProjectFileWorkflowForViewDto.ProjectFileWorkflow
                , UserName = getProjectFileWorkflowForViewDto.UserName 

                , ProjectFileFileName = getProjectFileWorkflowForViewDto.ProjectFileFileName 

            };

            return PartialView("_ViewProjectFileWorkflowModal", model);
        }


    }
}