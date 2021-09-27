using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectSubTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Improvement;
using GRC.Improvement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectSubTypes)]
    public class ProjectSubTypesController : GRCControllerBase
    {
        private readonly IProjectSubTypesAppService _projectSubTypesAppService;

        public ProjectSubTypesController(IProjectSubTypesAppService projectSubTypesAppService)
        {
            _projectSubTypesAppService = projectSubTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectSubTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectSubTypes_Create, AppPermissions.Pages_ProjectSubTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectSubTypeForEditOutput getProjectSubTypeForEditOutput;

				if (id.HasValue){
					getProjectSubTypeForEditOutput = await _projectSubTypesAppService.GetProjectSubTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectSubTypeForEditOutput = new GetProjectSubTypeForEditOutput{
						ProjectSubType = new CreateOrEditProjectSubTypeDto()
					};
				}

				var viewModel = new CreateOrEditProjectSubTypeModalViewModel()
				{
					ProjectSubType = getProjectSubTypeForEditOutput.ProjectSubType,
					ProjectTypeName = getProjectSubTypeForEditOutput.ProjectTypeName,
					ProjectSubTypeProjectTypeList = await _projectSubTypesAppService.GetAllProjectTypeForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectSubTypeModal(int id)
        {
			var getProjectSubTypeForViewDto = await _projectSubTypesAppService.GetProjectSubTypeForView(id);

            var model = new ProjectSubTypeViewModel()
            {
                ProjectSubType = getProjectSubTypeForViewDto.ProjectSubType
                , ProjectTypeName = getProjectSubTypeForViewDto.ProjectTypeName 

            };

            return PartialView("_ViewProjectSubTypeModal", model);
        }


    }
}