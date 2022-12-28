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
using Abp.UI;
using Abp.IO.Extensions;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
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
      
        [HttpPost]
        public async Task<ActionResult> AddFile(IFormCollection form)
        {

            if (Request.Form.Files.Count > 0)
            {

                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    byte[] fileBytes;
                    using (var stream = file.OpenReadStream())
                    {
                        fileBytes = stream.GetAllBytes();
                        //long fileSizeibKbs = fileSizeibBytes / 1024;
                        //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    }
                    CreateOrEditProjectFileWorkflowDto Pfw = new CreateOrEditProjectFileWorkflowDto();
                    Pfw.FileExtension = Path.GetExtension(file.FileName);
                    Pfw.Bytes = fileBytes;
                    Pfw.ContentType = file.ContentType;
                    Pfw.FileName = file.FileName;
                    Pfw.FileSize = file.Length;
                    Pfw.Id = Convert.ToInt32(form["id"]); 
                    Pfw.ProjectFileId = Convert.ToInt32(form["projectFileId"]);
                    Pfw.Status = Convert.ToInt32(form["status"]); ;
                    Pfw.Comment = form["comment"] ;
                    Pfw.UserId = AbpSession.UserId;
                    Pfw.ActivateFlow = Convert.ToBoolean(form["activateflow"]);

                    await _projectFileWorkflowsAppService.CreateOrEdit(Pfw);
                   // await CurrentUnitOfWork.SaveChangesAsync();
                
            }
            else
            {
                CreateOrEditProjectFileWorkflowDto Pfw = new CreateOrEditProjectFileWorkflowDto();
               
                Pfw.Id = Convert.ToInt32(form["id"]);
                Pfw.ProjectFileId = Convert.ToInt32(form["projectFileId"]);
                Pfw.Status = Convert.ToInt32(form["status"]); ;
                Pfw.Comment = form["comment"];
                Pfw.UserId = AbpSession.UserId;
                Pfw.ActivateFlow = Convert.ToBoolean(form["activateflow"]);

                await _projectFileWorkflowsAppService.CreateOrEdit(Pfw);
            }


            return Json(true);
        }
    }
}