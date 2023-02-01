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
using System.Text;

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
						ProjectFile = new CreateProjectFileDto()
					};
				}

				var viewModel = new CreateOrEditProjectFileModalViewModel()
				{
					ProjectFile = getProjectFileForEditOutput.ProjectFile,
					ProjectName = getProjectFileForEditOutput.ProjectName,
                    ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                    SelectedApproversId = await _projectFilesAppService.GetSelectedUser(id),
                    //	ProjectFileProjectList = await _projectFilesAppService.GetAllProjectForTableDropdown((int)getProjectFileForEditOutput.ProjectFile.RecordId),                
                };

				return PartialView("_CreateOrEditModal", viewModel);
			}

        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            byte[] bytes = getProjectFileForEditOutput.ProjectFile.Bytes;
            return File(bytes, getProjectFileForEditOutput.ProjectFile.ContentType, getProjectFileForEditOutput.ProjectFile.FileName);
        }
        public async Task<PartialViewResult> ViewProjectFileModal(int id,bool isDoc)
        {
            if (isDoc)
            {


                var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id, isDoc);

                var model = new ProjectFileViewModel()
                {
                    ProjectFile = getProjectFileForViewDto.ProjectFile
                    ,
                    ProjectName = getProjectFileForViewDto.ProjectName,
                    ProjectFiles = getProjectFileForViewDto.ProjectFiles

                };

                return PartialView("_ViewProjectFileModal", model);
            }
            else
            {
                var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id,false);

                var model = new ProjectFileViewModel()
                {
                    ProjectFile = getProjectFileForViewDto.ProjectFile
                    ,
                    ProjectName = getProjectFileForViewDto.ProjectName,
                    ProjectFiles = getProjectFileForViewDto.ProjectFiles

                };

                return PartialView("_ViewProjectFileModal", model);
            }
        }
        public async Task<PartialViewResult> RetentionFile(int id)
        {
           var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            var viewModel = new CreateOrEditProjectFileModalViewModel()
            {
                ProjectFile = getProjectFileForEditOutput.ProjectFile,
                ProjectName = getProjectFileForEditOutput.ProjectName,
            };

            return PartialView("_RetentionFile", viewModel);
        }
        public async Task<PartialViewResult> RestoreProjectFile(int id)
        {
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id,false);

            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile
                ,
                ProjectName = getProjectFileForViewDto.ProjectName,
                ProjectFiles = getProjectFileForViewDto.ProjectFiles

            };

            return PartialView("_RestoreProjectFile", model);
        }

        [HttpPost]
        public async Task<ViewComponentResult> DecisionResultVC(int id)
        {

            return ViewComponent("DecisionResult", new { id = id });
        }
        [HttpPost]
        public async Task<ViewComponentResult> ResolutionResultVC(int id)
        {

            return ViewComponent("ResolutionResult", new { id = id });
        }
        [HttpPost]
        public async Task<ViewComponentResult> WorkflowVC(int id)
        {

            return ViewComponent("Workflow", new { id = id });
        }
        public async Task<PartialViewResult> ProjectFileApprovalModal(int id)
        {
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id,false);

            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile,
                ProjectName = getProjectFileForViewDto.ProjectName

            };

            return PartialView("_ProjectFileApprovalModal", model);
        }



    }
}