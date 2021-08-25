using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskHazardResponsibilties;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskHazardResponsibilties)]
    public class RiskHazardResponsibiltiesController : GRCControllerBase
    {
        private readonly IRiskHazardResponsibiltiesAppService _riskHazardResponsibiltiesAppService;

        public RiskHazardResponsibiltiesController(IRiskHazardResponsibiltiesAppService riskHazardResponsibiltiesAppService)
        {
            _riskHazardResponsibiltiesAppService = riskHazardResponsibiltiesAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskHazardResponsibiltiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskHazardResponsibilties_Create, AppPermissions.Pages_RiskHazardResponsibilties_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskHazardResponsibiltyForEditOutput getRiskHazardResponsibiltyForEditOutput;

				if (id.HasValue){
					getRiskHazardResponsibiltyForEditOutput = await _riskHazardResponsibiltiesAppService.GetRiskHazardResponsibiltyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskHazardResponsibiltyForEditOutput = new GetRiskHazardResponsibiltyForEditOutput{
						RiskHazardResponsibilty = new CreateOrEditRiskHazardResponsibiltyDto()
					};
				}

				var viewModel = new CreateOrEditRiskHazardResponsibiltyViewModel()
				{
					RiskHazardResponsibilty = getRiskHazardResponsibiltyForEditOutput.RiskHazardResponsibilty,
					RiskHazardDescription = getRiskHazardResponsibiltyForEditOutput.RiskHazardDescription,
					UserName = getRiskHazardResponsibiltyForEditOutput.UserName,
					RiskHazardResponsibiltyRiskHazardList = await _riskHazardResponsibiltiesAppService.GetAllRiskHazardForTableDropdown(),
					RiskHazardResponsibiltyUserList = await _riskHazardResponsibiltiesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRiskHazardResponsibilty(int id)
        {
			var getRiskHazardResponsibiltyForViewDto = await _riskHazardResponsibiltiesAppService.GetRiskHazardResponsibiltyForView(id);

            var model = new RiskHazardResponsibiltyViewModel()
            {
                RiskHazardResponsibilty = getRiskHazardResponsibiltyForViewDto.RiskHazardResponsibilty
                , RiskHazardDescription = getRiskHazardResponsibiltyForViewDto.RiskHazardDescription 

                , UserName = getRiskHazardResponsibiltyForViewDto.UserName 

            };

            return View(model);
        }


    }
}