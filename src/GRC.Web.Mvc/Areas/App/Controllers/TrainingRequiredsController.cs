using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TrainingRequireds;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class TrainingRequiredsController : GRCControllerBase
    {
        private readonly ITrainingRequiredsAppService _trainingRequiredsAppService;

        public TrainingRequiredsController(ITrainingRequiredsAppService trainingRequiredsAppService)
        {
            _trainingRequiredsAppService = trainingRequiredsAppService;

        }

        public ActionResult Index()
        {
            var model = new TrainingRequiredsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetTrainingRequiredForEditOutput getTrainingRequiredForEditOutput;

            if (id.HasValue)
            {
                getTrainingRequiredForEditOutput = await _trainingRequiredsAppService.GetTrainingRequiredForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTrainingRequiredForEditOutput = new GetTrainingRequiredForEditOutput
                {
                    TrainingRequired = new CreateOrEditTrainingRequiredDto()
                };
            }

            var viewModel = new CreateOrEditTrainingRequiredModalViewModel()
            {
                TrainingRequired = getTrainingRequiredForEditOutput.TrainingRequired,
                UserName = getTrainingRequiredForEditOutput.UserName,
                TrainingRequiredUserList = await _trainingRequiredsAppService.GetAllUserForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewTrainingRequiredModal(int id)
        {
            var getTrainingRequiredForViewDto = await _trainingRequiredsAppService.GetTrainingRequiredForView(id);

            var model = new TrainingRequiredViewModel()
            {
                TrainingRequired = getTrainingRequiredForViewDto.TrainingRequired
                ,
                UserName = getTrainingRequiredForViewDto.UserName

            };

            return PartialView("_ViewTrainingRequiredModal", model);
        }

    }
}