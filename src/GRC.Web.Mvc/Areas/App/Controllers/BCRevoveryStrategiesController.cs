using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCRevoveryStrategies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCRevoveryStrategies)]
    public class BCRevoveryStrategiesController : GRCControllerBase
    {
        private readonly IBCRevoveryStrategiesAppService _bcRevoveryStrategiesAppService;

        public BCRevoveryStrategiesController(IBCRevoveryStrategiesAppService bcRevoveryStrategiesAppService)
        {
            _bcRevoveryStrategiesAppService = bcRevoveryStrategiesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCRevoveryStrategiesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCRevoveryStrategies_Create, AppPermissions.Pages_BCRevoveryStrategies_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCRevoveryStrategyForEditOutput getBCRevoveryStrategyForEditOutput;

            if (id.HasValue)
            {
                getBCRevoveryStrategyForEditOutput = await _bcRevoveryStrategiesAppService.GetBCRevoveryStrategyForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCRevoveryStrategyForEditOutput = new GetBCRevoveryStrategyForEditOutput
                {
                    BCRevoveryStrategy = new CreateOrEditBCRevoveryStrategyDto()
                };
            }

            var viewModel = new CreateOrEditBCRevoveryStrategyModalViewModel()
            {
                BCRevoveryStrategy = getBCRevoveryStrategyForEditOutput.BCRevoveryStrategy,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}