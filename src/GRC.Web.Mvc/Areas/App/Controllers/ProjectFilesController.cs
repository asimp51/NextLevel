using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectFiles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectFiles)]
    public class ProjectFilesController : GRCControllerBase
    {
        private readonly IProjectFilesAppService _projectFilesAppService;

        public ProjectFilesController(IProjectFilesAppService projectFilesAppService)
        {
            _projectFilesAppService = projectFilesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectFilesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ProjectFiles_Create, AppPermissions.Pages_ProjectFiles_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetProjectFileForEditOutput getProjectFileForEditOutput;

				if (id.HasValue){
					getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectFileForEditOutput = new GetProjectFileForEditOutput{
						ProjectFile = new CreateOrEditProjectFileDto()
					};
				}

				var viewModel = new CreateOrEditProjectFileModalViewModel()
				{
					ProjectFile = getProjectFileForEditOutput.ProjectFile,
					ProjectName = getProjectFileForEditOutput.ProjectName,
				//	ProjectFileProjectList = await _projectFilesAppService.GetAllProjectForTableDropdown((int)getProjectFileForEditOutput.ProjectFile.RecordId),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewProjectFileModal(int id)
        {
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id);

            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile
                ,
                ProjectName = getProjectFileForViewDto.ProjectName

            };

            return PartialView("_ViewProjectFileModal", model);
        }

        public async Task<PartialViewResult> ProjectFileApprovalModal(int id,string type)
        {
            ViewBag.Type = type;
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            var model = new GetProjectFileForEditOutput()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile,
                ProjectName = getProjectFileForViewDto.ProjectName

            };

            return PartialView("_ProjectFileApprovalModal", model);
        }

    }
}