using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskImpacts)]
    public class RiskImpactsController : GRCControllerBase
    {
        private readonly IRiskImpactsAppService _riskImpactsAppService;

        public RiskImpactsController(IRiskImpactsAppService riskImpactsAppService)
        {
            _riskImpactsAppService = riskImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskImpactsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_RiskImpacts_Create, AppPermissions.Pages_RiskImpacts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetRiskImpactForEditOutput getRiskImpactForEditOutput;

				if (id.HasValue){
					getRiskImpactForEditOutput = await _riskImpactsAppService.GetRiskImpactForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskImpactForEditOutput = new GetRiskImpactForEditOutput{
						RiskImpact = new CreateOrEditRiskImpactDto()
					};
				}

				var viewModel = new CreateOrEditRiskImpactModalViewModel()
				{
					RiskImpact = getRiskImpactForEditOutput.RiskImpact,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewRiskImpactModal(int id)
        {
			var getRiskImpactForViewDto = await _riskImpactsAppService.GetRiskImpactForView(id);

            var model = new RiskImpactViewModel()
            {
                RiskImpact = getRiskImpactForViewDto.RiskImpact
            };

            return PartialView("_ViewRiskImpactModal", model);
        }


    }
}