using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TrainingRegisters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class TrainingRegistersController : GRCControllerBase
    {
        private readonly ITrainingRegistersAppService _trainingRegistersAppService;

        public TrainingRegistersController(ITrainingRegistersAppService trainingRegistersAppService)
        {
            _trainingRegistersAppService = trainingRegistersAppService;

        }

        public ActionResult Index()
        {
            var model = new TrainingRegistersViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id,int? trainingId ,int? UserId, int? ParentId,string title , bool IsParticipants=false)
        {
            ViewBag.IsParticipants = IsParticipants;
            GetTrainingRegisterForEditOutput getTrainingRegisterForEditOutput;
            if (id!=0 && id!=null)
            {
                getTrainingRegisterForEditOutput = await _trainingRegistersAppService.GetTrainingRegisterForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTrainingRegisterForEditOutput = new GetTrainingRegisterForEditOutput
                {
                    TrainingRegister = new CreateOrEditTrainingRegisterDto{
                        TrainingId = trainingId,
                        UserId = UserId,
						ParentId= ParentId,
                        
					}
                };
                //getTrainingRegisterForEditOutput.TrainingRegister.StartDate = DateTime.Now;
                //getTrainingRegisterForEditOutput.TrainingRegister.EndDate = DateTime.Now;
                //getTrainingRegisterForEditOutput.TrainingRegister.Expiry = DateTime.Now;
                //getTrainingRegisterForEditOutput.TrainingRegister.BookingDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditTrainingRegisterModalViewModel()
            {
                TrainingRegister = getTrainingRegisterForEditOutput.TrainingRegister,
                TrainingTitle = getTrainingRegisterForEditOutput.TrainingTitle==null ?title : getTrainingRegisterForEditOutput.TrainingTitle,
                TrainingRegisterTrainingList = await _trainingRegistersAppService.GetAllTrainingForTableDropdown(),
				UserList = await _trainingRegistersAppService.UserListWithDepartment(),
				MyFiles = getTrainingRegisterForEditOutput.MyFiles,

				//	Users = (getSkillSetForEditOutput.SkillSet.Id != null ? await _trainingRegistersAppService.GetAllUserForTableDropdown(getSkillSetForEditOutput.SkillSet.Id.Value) : null),
			};

            return PartialView("_CreateOrEditModal", viewModel);
        }

		[HttpPost]
		public async Task<PartialViewResult> UploadMyEvidence(int? Id)
		{
			var model = new List<TrainingRegisterDto>();

			foreach (var file in Request.Form.Files)
			{
				string URL;
				if (file.Length > 0)
				{
					// var obj = new SkillSetResultDto();

					if (Id == null)
						URL = await _trainingRegistersAppService.UploadDocument(file, "Training");
					else
						URL = await _trainingRegistersAppService.UploadDocument(file, "Training/" + Id);

				
				}

			}
			if (Id == null)
				model = await _trainingRegistersAppService.GetFilesInSubfolder("Training");
			else
				model = await _trainingRegistersAppService.GetFilesInSubfolder("Training/" + Id );

			return PartialView("_UploadMyEvidence", model);
		}

		public async Task<IActionResult> ViewFile(string url, string ext)
		{

			if (ext == ".docx" || ext == ".xlsx" || ext == ".pptx")
			{

				return View(model: url);
			}
			else
			{
				var file = await _trainingRegistersAppService.DownloadDocument(url);

				return File(file.Item1, file.Item2);

			}
		}
		public async Task<IActionResult> DownloadFile(string url)
		{
			var file = await _trainingRegistersAppService.DownloadDocument(url);

			return File(file.Item1, file.Item2);
		}
		public async Task<JsonResult> DeleteFile(string url)
		{
			var file = await _trainingRegistersAppService.DeleteDocument(url);

			return Json(file);
		}
		public async Task<PartialViewResult> ViewTrainingRegisterModal(int id)
        {
            var getTrainingRegisterForViewDto = await _trainingRegistersAppService.GetTrainingRegisterForView(id);

            var model = new TrainingRegisterViewModel()
            {
                TrainingRegister = getTrainingRegisterForViewDto.TrainingRegister
                ,
                TrainingTitle = getTrainingRegisterForViewDto.TrainingTitle

            };

            return PartialView("_ViewTrainingRegisterModal", model);
        }

    }
}