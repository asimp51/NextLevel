using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskMitigations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskMitigations)]
    public class RiskMitigationsController : GRCControllerBase
    {
        private readonly IRiskMitigationsAppService _riskMitigationsAppService;

        public RiskMitigationsController(IRiskMitigationsAppService riskMitigationsAppService)
        {
            _riskMitigationsAppService = riskMitigationsAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskMitigationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskMitigations_Create, AppPermissions.Pages_RiskMitigations_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskMitigationForEditOutput getRiskMitigationForEditOutput;

				if (id.HasValue){
					getRiskMitigationForEditOutput = await _riskMitigationsAppService.GetRiskMitigationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskMitigationForEditOutput = new GetRiskMitigationForEditOutput{
						RiskMitigation = new CreateOrEditRiskMitigationDto()
					};
				}

				var viewModel = new CreateOrEditRiskMitigationViewModel()
				{
					RiskMitigation = getRiskMitigationForEditOutput.RiskMitigation,
					RiskHazardDescription = getRiskMitigationForEditOutput.RiskHazardDescription,
					RiskMitigationRiskHazardList = await _riskMitigationsAppService.GetAllRiskHazardForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRiskMitigation(int id)
        {
			var getRiskMitigationForViewDto = await _riskMitigationsAppService.GetRiskMitigationForView(id);

            var model = new RiskMitigationViewModel()
            {
                RiskMitigation = getRiskMitigationForViewDto.RiskMitigation
                , RiskHazardDescription = getRiskMitigationForViewDto.RiskHazardDescription 

            };

            return View(model);
        }


    }
}