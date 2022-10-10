using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectAssignees;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectAssignees)]
    public class ProjectAssigneesController : GRCControllerBase
    {
        private readonly IProjectAssigneesAppService _projectAssigneesAppService;

        public ProjectAssigneesController(IProjectAssigneesAppService projectAssigneesAppService)
        {
            _projectAssigneesAppService = projectAssigneesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectAssigneesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ProjectAssignees_Create, AppPermissions.Pages_ProjectAssignees_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetProjectAssigneeForEditOutput getProjectAssigneeForEditOutput;

				if (id.HasValue){
					getProjectAssigneeForEditOutput = await _projectAssigneesAppService.GetProjectAssigneeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectAssigneeForEditOutput = new GetProjectAssigneeForEditOutput{
						ProjectAssignee = new CreateOrEditProjectAssigneeDto()
					};
				}

				var viewModel = new CreateOrEditProjectAssigneeViewModel()
				{
					ProjectAssignee = getProjectAssigneeForEditOutput.ProjectAssignee,
					ProjectName = getProjectAssigneeForEditOutput.ProjectName,
					UserName = getProjectAssigneeForEditOutput.UserName,
					ProjectAssigneeProjectList = await _projectAssigneesAppService.GetAllProjectForTableDropdown(),
					ProjectAssigneeUserList = await _projectAssigneesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewProjectAssignee(int id)
        {
			var getProjectAssigneeForViewDto = await _projectAssigneesAppService.GetProjectAssigneeForView(id);

            var model = new ProjectAssigneeViewModel()
            {
                ProjectAssignee = getProjectAssigneeForViewDto.ProjectAssignee
                , ProjectName = getProjectAssigneeForViewDto.ProjectName 

                , UserName = getProjectAssigneeForViewDto.UserName 

            };

            return View(model);
        }


    }
}