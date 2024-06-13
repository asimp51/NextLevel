using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskCauses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskCausesController : GRCControllerBase
    {
        private readonly IRiskCausesAppService _riskCausesAppService;

        public RiskCausesController(IRiskCausesAppService riskCausesAppService)
        {
            _riskCausesAppService = riskCausesAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskCausesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskCauseForEditOutput getRiskCauseForEditOutput;

            if (id.HasValue)
            {
                getRiskCauseForEditOutput = await _riskCausesAppService.GetRiskCauseForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskCauseForEditOutput = new GetRiskCauseForEditOutput
                {
                    RiskCause = new CreateOrEditRiskCauseDto()
                };
            }

            var viewModel = new CreateOrEditRiskCauseModalViewModel()
            {
                RiskCause = getRiskCauseForEditOutput.RiskCause,
                RiskHazardDescription = getRiskCauseForEditOutput.RiskHazardDescription,
                RiskCauseRiskHazardList = await _riskCausesAppService.GetAllRiskHazardForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskCauseModal(int id)
        {
            var getRiskCauseForViewDto = await _riskCausesAppService.GetRiskCauseForView(id);

            var model = new RiskCauseViewModel()
            {
                RiskCause = getRiskCauseForViewDto.RiskCause
                ,
                RiskHazardDescription = getRiskCauseForViewDto.RiskHazardDescription

            };

            return PartialView("_ViewRiskCauseModal", model);
        }

    }
}