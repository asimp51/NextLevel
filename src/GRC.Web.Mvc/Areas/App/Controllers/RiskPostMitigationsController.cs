using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskPostMitigations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskPostMitigationsController : GRCControllerBase
    {
        private readonly IRiskPostMitigationsAppService _riskPostMitigationsAppService;

        public RiskPostMitigationsController(IRiskPostMitigationsAppService riskPostMitigationsAppService)
        {
            _riskPostMitigationsAppService = riskPostMitigationsAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskPostMitigationsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskPostMitigationForEditOutput getRiskPostMitigationForEditOutput;

            if (id.HasValue)
            {
                getRiskPostMitigationForEditOutput = await _riskPostMitigationsAppService.GetRiskPostMitigationForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskPostMitigationForEditOutput = new GetRiskPostMitigationForEditOutput
                {
                    RiskPostMitigation = new CreateOrEditRiskPostMitigationDto()
                };
            }

            var viewModel = new CreateOrEditRiskPostMitigationModalViewModel()
            {
                RiskPostMitigation = getRiskPostMitigationForEditOutput.RiskPostMitigation,
                RiskHazardDescription = getRiskPostMitigationForEditOutput.RiskHazardDescription,
                RiskPostMitigationRiskHazardList = await _riskPostMitigationsAppService.GetAllRiskHazardForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskPostMitigationModal(int id)
        {
            var getRiskPostMitigationForViewDto = await _riskPostMitigationsAppService.GetRiskPostMitigationForView(id);

            var model = new RiskPostMitigationViewModel()
            {
                RiskPostMitigation = getRiskPostMitigationForViewDto.RiskPostMitigation
                ,
                RiskHazardDescription = getRiskPostMitigationForViewDto.RiskHazardDescription

            };

            return PartialView("_ViewRiskPostMitigationModal", model);
        }

    }
}