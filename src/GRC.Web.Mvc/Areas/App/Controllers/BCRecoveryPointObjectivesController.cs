using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCRecoveryPointObjectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives)]
    public class BCRecoveryPointObjectivesController : GRCControllerBase
    {
        private readonly IBCRecoveryPointObjectivesAppService _bcRecoveryPointObjectivesAppService;

        public BCRecoveryPointObjectivesController(IBCRecoveryPointObjectivesAppService bcRecoveryPointObjectivesAppService)
        {
            _bcRecoveryPointObjectivesAppService = bcRecoveryPointObjectivesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCRecoveryPointObjectivesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives_Create, AppPermissions.Pages_BCRecoveryPointObjectives_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCRecoveryPointObjectiveForEditOutput getBCRecoveryPointObjectiveForEditOutput;

            if (id.HasValue)
            {
                getBCRecoveryPointObjectiveForEditOutput = await _bcRecoveryPointObjectivesAppService.GetBCRecoveryPointObjectiveForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCRecoveryPointObjectiveForEditOutput = new GetBCRecoveryPointObjectiveForEditOutput
                {
                    BCRecoveryPointObjective = new CreateOrEditBCRecoveryPointObjectiveDto()
                };
            }

            var viewModel = new CreateOrEditBCRecoveryPointObjectiveModalViewModel()
            {
                BCRecoveryPointObjective = getBCRecoveryPointObjectiveForEditOutput.BCRecoveryPointObjective,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}