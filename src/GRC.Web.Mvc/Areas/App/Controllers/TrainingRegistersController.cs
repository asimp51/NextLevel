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

        public async Task<PartialViewResult> CreateOrEditModal(int? id,int trainingId ,bool IsEdit)
        {
            GetTrainingRegisterForEditOutput getTrainingRegisterForEditOutput;
            ViewBag.IsEdit= IsEdit;
            if (id.HasValue)
            {
                getTrainingRegisterForEditOutput = await _trainingRegistersAppService.GetTrainingRegisterForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTrainingRegisterForEditOutput = new GetTrainingRegisterForEditOutput
                {
                    TrainingRegister = new CreateOrEditTrainingRegisterDto{
                        TrainingId = trainingId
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
                TrainingTitle = getTrainingRegisterForEditOutput.TrainingTitle,
                TrainingRegisterTrainingList = await _trainingRegistersAppService.GetAllTrainingForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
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