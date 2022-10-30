using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectTags;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectTags)]
    public class ProjectTagsController : GRCControllerBase
    {
        private readonly IProjectTagsAppService _projectTagsAppService;

        public ProjectTagsController(IProjectTagsAppService projectTagsAppService)
        {
            _projectTagsAppService = projectTagsAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectTagsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectTags_Create, AppPermissions.Pages_ProjectTags_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectTagForEditOutput getProjectTagForEditOutput;

				if (id.HasValue){
					getProjectTagForEditOutput = await _projectTagsAppService.GetProjectTagForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectTagForEditOutput = new GetProjectTagForEditOutput{
						ProjectTag = new CreateOrEditProjectTagDto()
					};
				}

				var viewModel = new CreateOrEditProjectTagModalViewModel()
				{
					ProjectTag = getProjectTagForEditOutput.ProjectTag,
					ProjectName = getProjectTagForEditOutput.ProjectName,
					ProjectTagProjectList = await _projectTagsAppService.GetAllProjectForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectTagModal(int id)
        {
			var getProjectTagForViewDto = await _projectTagsAppService.GetProjectTagForView(id);

            var model = new ProjectTagViewModel()
            {
                ProjectTag = getProjectTagForViewDto.ProjectTag
                , ProjectName = getProjectTagForViewDto.ProjectName 

            };

            return PartialView("_ViewProjectTagModal", model);
        }


    }
}