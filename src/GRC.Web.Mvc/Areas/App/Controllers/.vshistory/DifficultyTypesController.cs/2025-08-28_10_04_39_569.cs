using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DifficultyTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCN.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.BCM;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DifficultyTypes)]
    public class DifficultyTypesController : GRCControllerBase
    {
        private readonly IDifficultyTypesAppService _difficultyTypesAppService;

        public DifficultyTypesController(IDifficultyTypesAppService difficultyTypesAppService)
        {
            _difficultyTypesAppService = difficultyTypesAppService;

        }

        public ActionResult Index()
        {
            var model = new DifficultyTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_DifficultyTypes_Create, AppPermissions.Pages_DifficultyTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetDifficultyTypeForEditOutput getDifficultyTypeForEditOutput;

            if (id.HasValue)
            {
                getDifficultyTypeForEditOutput = await _difficultyTypesAppService.GetDifficultyTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getDifficultyTypeForEditOutput = new GetDifficultyTypeForEditOutput
                {
                    DifficultyType = new CreateOrEditDifficultyTypeDto()
                };
            }

            var viewModel = new CreateOrEditDifficultyTypeModalViewModel()
            {
                DifficultyType = getDifficultyTypeForEditOutput.DifficultyType,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}