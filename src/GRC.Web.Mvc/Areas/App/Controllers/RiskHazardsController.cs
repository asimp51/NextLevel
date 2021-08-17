using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskHazards)]
    public class RiskHazardsController : GRCControllerBase
    {
        private readonly IRiskHazardsAppService _riskHazardsAppService;

        public RiskHazardsController(IRiskHazardsAppService riskHazardsAppService)
        {
            _riskHazardsAppService = riskHazardsAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskHazardsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskHazards_Create, AppPermissions.Pages_RiskHazards_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskHazardForEditOutput getRiskHazardForEditOutput;

				if (id.HasValue){
					getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskHazardForEditOutput = new GetRiskHazardForEditOutput{
						RiskHazard = new CreateOrEditRiskHazardDto()
					};
				}

				var viewModel = new CreateOrEditRiskHazardViewModel()
				{
					RiskHazard = getRiskHazardForEditOutput.RiskHazard,
					RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
					RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
					RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
					RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRiskHazard(int id)
        {
			var getRiskHazardForViewDto = await _riskHazardsAppService.GetRiskHazardForView(id);

            var model = new RiskHazardViewModel()
            {
                RiskHazard = getRiskHazardForViewDto.RiskHazard
                , RiskImpactTitle = getRiskHazardForViewDto.RiskImpactTitle 

                , RiskTypeTitle = getRiskHazardForViewDto.RiskTypeTitle 

            };

            return View(model);
        }


    }
}