using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillSetTrainings;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class SkillSetTrainingsController : GRCControllerBase
    {
        private readonly ISkillSetTrainingsAppService _skillSetTrainingsAppService;

        public SkillSetTrainingsController(ISkillSetTrainingsAppService skillSetTrainingsAppService)
        {
            _skillSetTrainingsAppService = skillSetTrainingsAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillSetTrainingsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSkillSetTrainingForEditOutput getSkillSetTrainingForEditOutput;

            if (id.HasValue)
            {
                getSkillSetTrainingForEditOutput = await _skillSetTrainingsAppService.GetSkillSetTrainingForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSkillSetTrainingForEditOutput = new GetSkillSetTrainingForEditOutput
                {
                    SkillSetTraining = new CreateOrEditSkillSetTrainingDto()
                };
                getSkillSetTrainingForEditOutput.SkillSetTraining.ExpiryDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditSkillSetTrainingModalViewModel()
            {
                SkillSetTraining = getSkillSetTrainingForEditOutput.SkillSetTraining,
                SkillSetTitle = getSkillSetTrainingForEditOutput.SkillSetTitle,
                TrainingTitle = getSkillSetTrainingForEditOutput.TrainingTitle,
                SkillSetTrainingSkillSetList = await _skillSetTrainingsAppService.GetAllSkillSetForTableDropdown(),
                SkillSetTrainingTrainingList = await _skillSetTrainingsAppService.GetAllTrainingForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillSetTrainingModal(int id)
        {
            var getSkillSetTrainingForViewDto = await _skillSetTrainingsAppService.GetSkillSetTrainingForView(id);

            var model = new SkillSetTrainingViewModel()
            {
                SkillSetTraining = getSkillSetTrainingForViewDto.SkillSetTraining
                ,
                SkillSetTitle = getSkillSetTrainingForViewDto.SkillSetTitle

                ,
                TrainingTitle = getSkillSetTrainingForViewDto.TrainingTitle

            };

            return PartialView("_ViewSkillSetTrainingModal", model);
        }

    }
}