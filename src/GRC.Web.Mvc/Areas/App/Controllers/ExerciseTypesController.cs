using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ExerciseTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ExerciseTypes)]
    public class ExerciseTypesController : GRCControllerBase
    {
        private readonly IExerciseTypesAppService _exerciseTypesAppService;

        public ExerciseTypesController(IExerciseTypesAppService exerciseTypesAppService)
        {
            _exerciseTypesAppService = exerciseTypesAppService;

        }

        public ActionResult Index()
        {
            var model = new ExerciseTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ExerciseTypes_Create, AppPermissions.Pages_ExerciseTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetExerciseTypeForEditOutput getExerciseTypeForEditOutput;

            if (id.HasValue)
            {
                getExerciseTypeForEditOutput = await _exerciseTypesAppService.GetExerciseTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getExerciseTypeForEditOutput = new GetExerciseTypeForEditOutput
                {
                    ExerciseType = new CreateOrEditExerciseTypeDto()
                };
            }

            var viewModel = new CreateOrEditExerciseTypeModalViewModel()
            {
                ExerciseType = getExerciseTypeForEditOutput.ExerciseType,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}