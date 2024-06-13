using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskConsequences;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskConsequencesController : GRCControllerBase
    {
        private readonly IRiskConsequencesAppService _riskConsequencesAppService;

        public RiskConsequencesController(IRiskConsequencesAppService riskConsequencesAppService)
        {
            _riskConsequencesAppService = riskConsequencesAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskConsequencesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskConsequenceForEditOutput getRiskConsequenceForEditOutput;

            if (id.HasValue)
            {
                getRiskConsequenceForEditOutput = await _riskConsequencesAppService.GetRiskConsequenceForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskConsequenceForEditOutput = new GetRiskConsequenceForEditOutput
                {
                    RiskConsequence = new CreateOrEditRiskConsequenceDto()
                };
            }

            var viewModel = new CreateOrEditRiskConsequenceModalViewModel()
            {
                RiskConsequence = getRiskConsequenceForEditOutput.RiskConsequence,
                RiskHazardDescription = getRiskConsequenceForEditOutput.RiskHazardDescription,
                RiskConsequenceRiskHazardList = await _riskConsequencesAppService.GetAllRiskHazardForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskConsequenceModal(int id)
        {
            var getRiskConsequenceForViewDto = await _riskConsequencesAppService.GetRiskConsequenceForView(id);

            var model = new RiskConsequenceViewModel()
            {
                RiskConsequence = getRiskConsequenceForViewDto.RiskConsequence
                ,
                RiskHazardDescription = getRiskConsequenceForViewDto.RiskHazardDescription

            };

            return PartialView("_ViewRiskConsequenceModal", model);
        }

    }
}