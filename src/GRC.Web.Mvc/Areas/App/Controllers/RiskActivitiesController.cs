using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskActivities)]
    public class RiskActivitiesController : GRCControllerBase
    {
        private readonly IRiskActivitiesAppService _riskActivitiesAppService;

        public RiskActivitiesController(IRiskActivitiesAppService riskActivitiesAppService)
        {
            _riskActivitiesAppService = riskActivitiesAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskActivitiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskActivities_Create, AppPermissions.Pages_RiskActivities_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskActivityForEditOutput getRiskActivityForEditOutput;

				if (id.HasValue){
					getRiskActivityForEditOutput = await _riskActivitiesAppService.GetRiskActivityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskActivityForEditOutput = new GetRiskActivityForEditOutput{
						RiskActivity = new CreateOrEditRiskActivityDto()
					};
				}

				var viewModel = new CreateOrEditRiskActivityViewModel()
				{
					RiskActivity = getRiskActivityForEditOutput.RiskActivity,
					RiskTitle = getRiskActivityForEditOutput.RiskTitle,
					RiskActivityRiskList = await _riskActivitiesAppService.GetAllRiskForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRiskActivity(int id)
        {
			var getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivityForView(id);

            var model = new RiskActivityViewModel()
            {
                RiskActivity = getRiskActivityForViewDto.RiskActivity
                , RiskTitle = getRiskActivityForViewDto.RiskTitle 

            };

            return View(model);
        }


    }
}