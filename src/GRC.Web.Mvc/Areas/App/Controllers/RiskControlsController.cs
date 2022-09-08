using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskControls;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskControls)]
    public class RiskControlsController : GRCControllerBase
    {
        private readonly IRiskControlsAppService _riskControlsAppService;

        public RiskControlsController(IRiskControlsAppService riskControlsAppService)
        {
            _riskControlsAppService = riskControlsAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskControlsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskControls_Create, AppPermissions.Pages_RiskControls_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskControlForEditOutput getRiskControlForEditOutput;

				if (id.HasValue){
					getRiskControlForEditOutput = await _riskControlsAppService.GetRiskControlForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskControlForEditOutput = new GetRiskControlForEditOutput{
						RiskControl = new CreateOrEditRiskControlDto()
					};
				}

				var viewModel = new CreateOrEditRiskControlViewModel()
				{
					RiskControl = getRiskControlForEditOutput.RiskControl,
					RiskHazardDescription = getRiskControlForEditOutput.RiskHazardDescription,
					RiskControlRiskHazardList = await _riskControlsAppService.GetAllRiskHazardForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRiskControl(int id)
        {
			var getRiskControlForViewDto = await _riskControlsAppService.GetRiskControlForView(id);

            var model = new RiskControlViewModel()
            {
                RiskControl = getRiskControlForViewDto.RiskControl
                , RiskHazardDescription = getRiskControlForViewDto.RiskHazardDescription 

            };

            return View(model);
        }


    }
}