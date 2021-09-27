using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Improvement;
using GRC.Improvement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectTypes)]
    public class ProjectTypesController : GRCControllerBase
    {
        private readonly IProjectTypesAppService _projectTypesAppService;

        public ProjectTypesController(IProjectTypesAppService projectTypesAppService)
        {
            _projectTypesAppService = projectTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectTypes_Create, AppPermissions.Pages_ProjectTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectTypeForEditOutput getProjectTypeForEditOutput;

				if (id.HasValue){
					getProjectTypeForEditOutput = await _projectTypesAppService.GetProjectTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectTypeForEditOutput = new GetProjectTypeForEditOutput{
						ProjectType = new CreateOrEditProjectTypeDto()
					};
				}

				var viewModel = new CreateOrEditProjectTypeModalViewModel()
				{
					ProjectType = getProjectTypeForEditOutput.ProjectType,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectTypeModal(int id)
        {
			var getProjectTypeForViewDto = await _projectTypesAppService.GetProjectTypeForView(id);

            var model = new ProjectTypeViewModel()
            {
                ProjectType = getProjectTypeForViewDto.ProjectType
            };

            return PartialView("_ViewProjectTypeModal", model);
        }


    }
}