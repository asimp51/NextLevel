using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCExercises;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.MRM;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCExercises)]
    public class BCExercisesController : GRCControllerBase
    {
        private readonly IBCExercisesAppService _bcExercisesAppService;

        public BCExercisesController(IBCExercisesAppService bcExercisesAppService)
        {
            _bcExercisesAppService = bcExercisesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCExercisesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCExercises_Create, AppPermissions.Pages_BCExercises_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCExerciseForEditOutput getBCExerciseForEditOutput;

            if (id.HasValue)
            {
                getBCExerciseForEditOutput = await _bcExercisesAppService.GetBCExerciseForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCExerciseForEditOutput = new GetBCExerciseForEditOutput
                {
                    BCExercise = new CreateOrEditBCExerciseDto()
                };
                getBCExerciseForEditOutput.BCExercise.ScheduledDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditBCExerciseModalViewModel()
            {
                BCExercise = getBCExerciseForEditOutput.BCExercise,
                ExerciseTypeTitle = getBCExerciseForEditOutput.ExerciseTypeTitle,
                DifficultyTypeTitle = getBCExerciseForEditOutput.DifficultyTypeTitle,
                BCExerciseExerciseTypeList = await _bcExercisesAppService.GetAllExerciseTypeForTableDropdown(),
                BCExerciseDifficultyTypeList = await _bcExercisesAppService.GetAllDifficultyTypeForTableDropdown(),
                BCExerciseUserList = await _bcExercisesAppService.UserListWithDepartment(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ExecuteExerciseModal(int? id)
        {
            GetBCExerciseForEditOutput getBCExerciseForEditOutput;

          
            getBCExerciseForEditOutput = await _bcExercisesAppService.GetBCExerciseForEdit(new EntityDto { Id = (int)id });
           

            var viewModel = new CreateOrEditBCExerciseModalViewModel()
            {
                ExecuteExercise = getBCExerciseForEditOutput.ExecuteExercise ?? new CreateOrEditBCExerciseDto1(),
                ExerciseTypeTitle = getBCExerciseForEditOutput.ExerciseTypeTitle,
                DifficultyTypeTitle = getBCExerciseForEditOutput.DifficultyTypeTitle,
                BCExerciseExerciseTypeList = await _bcExercisesAppService.GetAllExerciseTypeForTableDropdown(),
                BCExerciseDifficultyTypeList = await _bcExercisesAppService.GetAllDifficultyTypeForTableDropdown(),
                BCExerciseBCPlanList = await _bcExercisesAppService.GetAllBCPlanForTableDropdown(),
                BCExerciseUserList = await _bcExercisesAppService.UserListWithDepartment(),

            };

            return PartialView("_ExecuteExerciseModal", viewModel);
        }

    }
}