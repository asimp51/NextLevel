using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskTypeExamples;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskTypeExamplesController : GRCControllerBase
    {
        private readonly IRiskTypeExamplesAppService _riskTypeExamplesAppService;

        public RiskTypeExamplesController(IRiskTypeExamplesAppService riskTypeExamplesAppService)
        {
            _riskTypeExamplesAppService = riskTypeExamplesAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskTypeExamplesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskTypeExampleForEditOutput getRiskTypeExampleForEditOutput;

            if (id.HasValue)
            {
                getRiskTypeExampleForEditOutput = await _riskTypeExamplesAppService.GetRiskTypeExampleForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskTypeExampleForEditOutput = new GetRiskTypeExampleForEditOutput
                {
                    RiskTypeExample = new CreateOrEditRiskTypeExampleDto()
                };
            }

            var viewModel = new CreateOrEditRiskTypeExampleModalViewModel()
            {
                RiskTypeExample = getRiskTypeExampleForEditOutput.RiskTypeExample,
                RiskTypeTitle = getRiskTypeExampleForEditOutput.RiskTypeTitle,
                RiskTypeExampleRiskTypeList = await _riskTypeExamplesAppService.GetAllRiskTypeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        //public async Task<PartialViewResult> ViewRiskTypeExampleModal(int id)
        //{
        //    var getRiskTypeExampleForViewDto = await _riskTypeExamplesAppService.GetRiskTypeExampleForView(id);

        //    var model = new RiskTypeExampleViewModel()
        //    {
        //        RiskTypeExample = getRiskTypeExampleForViewDto.RiskTypeExample
        //        ,
        //        RiskTypeTitle = getRiskTypeExampleForViewDto.RiskTypeTitle

        //    };

        //    return PartialView("_ViewRiskTypeExampleModal", model);
        //}

    }
}