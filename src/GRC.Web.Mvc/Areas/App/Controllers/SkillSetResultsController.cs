using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillSetResults;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Authorization.Users;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Abp.Runtime.Session;
using GRC.MultiTenancy;
using System.IO;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class SkillSetResultsController : GRCControllerBase
    {
        private readonly ISkillSetResultsAppService _skillSetResultsAppService;

        public SkillSetResultsController(ISkillSetResultsAppService skillSetResultsAppService)
        {
            _skillSetResultsAppService = skillSetResultsAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillSetResultsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? skillSetId, int? UserId, int? ParentId, string title ,string UserName)
        {
            GetSkillSetResultForEditOutput getSkillSetResultForEditOutput;

            if (id!=0)
            {
                getSkillSetResultForEditOutput = await _skillSetResultsAppService.GetSkillSetResultForEdit(new EntityDto { Id = (int)id });
                getSkillSetResultForEditOutput.SkillSetResult.Title = title;
			//	getSkillSetResultForEditOutput.SkillSetResult.ManagerId = await _skillSetResultsAppService.GetUserManagerId(UserId.Value);
				getSkillSetResultForEditOutput.SkillSetResult.Username = UserName;

			}
			else
            {
                getSkillSetResultForEditOutput = new GetSkillSetResultForEditOutput
                {
                    SkillSetResult = new CreateOrEditSkillSetResultDto
					{
						SkillSetId = skillSetId.Value,
						UserId = UserId,
                        ParentId= ParentId,
                        ManagerId =await _skillSetResultsAppService.GetUserManagerId(UserId.Value),
                        Username=UserName,
                        Title=title,
					}
				};
            }

            var viewModel = new CreateOrEditSkillSetResultModalViewModel()
            {
                SkillSetResult = getSkillSetResultForEditOutput.SkillSetResult,
				UserList = await _skillSetResultsAppService.UserListWithDepartment(),
				MyFiles= getSkillSetResultForEditOutput.MyFiles,
				ManagerFiles = getSkillSetResultForEditOutput.ManagerFiles,

			};

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillSetResultModal(int id)
        {
            var getSkillSetResultForViewDto = await _skillSetResultsAppService.GetSkillSetResultForView(id);

            var model = new SkillSetResultViewModel()
            {
                SkillSetResult = getSkillSetResultForViewDto.SkillSetResult
            };

            return PartialView("_ViewSkillSetResultModal", model);
        }


        //[HttpPost]
        //public async Task<PartialViewResult> UploadMyEvidence(int? Id,int userId)
        //{
        //          var model = new List<SkillSetResultDto>();

        //	foreach (var file in Request.Form.Files)
        //	{
        //              string URL;
        //		if (file.Length > 0)
        //		{
        //                 // var obj = new SkillSetResultDto();

        //			if (Id == null)
        //			 URL = await _skillSetResultsAppService.UploadDocument(file, "SkillSetResult/"+ userId + "/MyEvidence");
        //                  else
        //		     URL = await _skillSetResultsAppService.UploadDocument(file, "SkillSetResult/" + userId + "/" + Id+ "/MyEvidence");

        //   //               obj.URL = URL;
        //			//obj.FileName = Path.GetFileNameWithoutExtension(file.FileName);
        //   //               obj.FileExtension = Path.GetExtension(file.FileName);
        //   //               model.Add(obj);
        //			//var fileName = Path.GetFileName(file.ContentType);
        //			//var path = Path.Combine(Server.MapPath("~/App_Data/uploads"), fileName);
        //			//file.SaveAs(path);
        //		}

        //	}
        //	if (Id == null)
        //		model = await _skillSetResultsAppService.GetFilesInSubfolder("SkillSetResult/"+ userId + "/MyEvidence");
        //	else
        //		model = await _skillSetResultsAppService.GetFilesInSubfolder("SkillSetResult/"+ userId + "/" + Id + "/MyEvidence");

        //	return PartialView("_UploadMyEvidence", model);
        //}

        //[HttpPost]
        //public async Task<PartialViewResult> UploadManagerEvidence(int? Id, int userId)
        //{
        //	var model = new List<SkillSetResultDto>();

        //	foreach (var file in Request.Form.Files)
        //	{
        //		string URL;

        //		if (file.Length > 0)
        //		{
        //			//var obj = new SkillSetResultDto();
        //                  if (Id == null)
        //                      URL = await _skillSetResultsAppService.UploadDocument(file, "SkillSetResult/"+ userId + "/ManagerEvidence");
        //                  else
        //                  {
        //                      URL = await _skillSetResultsAppService.UploadDocument(file, "SkillSetResult/"+ userId + "/" + Id+ "/ManagerEvidence");


        //			}
        //			//obj.URL = URL;
        //			//obj.FileName = Path.GetFileNameWithoutExtension(file.FileName);
        //			//obj.FileExtension = Path.GetExtension(file.FileName);
        //			//model.Add(obj);
        //		}
        //	}

        //	if (Id == null)
        //		model = await _skillSetResultsAppService.GetFilesInSubfolder("SkillSetResult/"+ userId + "/ManagerEvidence");
        //	else
        //		model = await _skillSetResultsAppService.GetFilesInSubfolder("SkillSetResult/"+ userId + "/" + Id + "/ManagerEvidence");

        //	return PartialView("_UploadManagerEvidence", model);
        //}



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrEditWithFiles([FromForm] CreateOrEditSkillSetResultDto input)
        {
            // Handle MyEvidenceFiles

          var Id=  await _skillSetResultsAppService.CreateOrEdit(input);

            var myEvidenceFiles = Request.Form.Files.GetFiles("MyEvidenceFiles");
            foreach (var file in myEvidenceFiles)
            {
                if (file.Length > 0)
                {
                    await _skillSetResultsAppService.UploadDocument(file, $"SkillSetResult/{Id}/MyEvidence");
                }
            }

            // Handle ManagerEvidenceFiles
            var managerEvidenceFiles = Request.Form.Files.GetFiles("ManagerEvidenceFiles");
            foreach (var file in managerEvidenceFiles)
            {
                if (file.Length > 0)
                {
                    await _skillSetResultsAppService.UploadDocument(file, $"SkillSetResult/{Id}/ManagerEvidence");
                }
            }

            // Save the rest of the form data

            return Json(new { success = true });
        }
        public async Task<IActionResult> ViewFile(string url, string ext)
		{

			if (ext == ".docx" || ext == ".xlsx" || ext == ".pptx")
			{
				
				return View(model: url);
			}
			else
			{
				var file = await _skillSetResultsAppService.DownloadDocument(url);

				return File(file.Item1, file.Item2);

			}
		}

		public async Task<IActionResult> DownloadFile(string url)
		{
			var file = await _skillSetResultsAppService.DownloadDocument(url);

			return File(file.Item1, file.Item2);
		}
		public async Task<JsonResult> DeleteFile(string url)
		{
			var file = await _skillSetResultsAppService.DeleteDocument(url);

			return Json(file);
		}

	}
}