using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIRisks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class KPIRisksController : GRCControllerBase
    {
        private readonly IKPIRisksAppService _kpiRisksAppService;

        public KPIRisksController(IKPIRisksAppService kpiRisksAppService)
        {
            _kpiRisksAppService = kpiRisksAppService;

        }

        public ActionResult Index()
        {
            var model = new KPIRisksViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetKPIRiskForEditOutput getKPIRiskForEditOutput;

            if (id.HasValue)
            {
                getKPIRiskForEditOutput = await _kpiRisksAppService.GetKPIRiskForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getKPIRiskForEditOutput = new GetKPIRiskForEditOutput
                {
                    KPIRisk = new CreateOrEditKPIRiskDto()
                };
            }

            var viewModel = new CreateOrEditKPIRiskViewModel()
            {
                KPIRisk = getKPIRiskForEditOutput.KPIRisk,
                KPIKPIName = getKPIRiskForEditOutput.KPIKPIName,
                RiskTitle = getKPIRiskForEditOutput.RiskTitle,
                KPIRiskKPIList = await _kpiRisksAppService.GetAllKPIForTableDropdown(),
                KPIRiskRiskList = await _kpiRisksAppService.GetAllRiskForTableDropdown(),
            };

            return View(viewModel);
        }

        public async Task<ActionResult> ViewKPIRisk(int id)
        {
            var getKPIRiskForViewDto = await _kpiRisksAppService.GetKPIRiskForView(id);

            var model = new KPIRiskViewModel()
            {
                KPIRisk = getKPIRiskForViewDto.KPIRisk
                ,
                KPIKPIName = getKPIRiskForViewDto.KPIKPIName

                ,
                RiskTitle = getKPIRiskForViewDto.RiskTitle

            };

            return View(model);
        }

    }
}