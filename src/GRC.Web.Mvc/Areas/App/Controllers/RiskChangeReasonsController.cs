using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskChangeReasons;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskChangeReasons)]
    public class RiskChangeReasonsController : GRCControllerBase
    {
        private readonly IRiskChangeReasonsAppService _riskChangeReasonsAppService;

        public RiskChangeReasonsController(IRiskChangeReasonsAppService riskChangeReasonsAppService)
        {
            _riskChangeReasonsAppService = riskChangeReasonsAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskChangeReasonsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_RiskChangeReasons_Create, AppPermissions.Pages_RiskChangeReasons_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetRiskChangeReasonForEditOutput getRiskChangeReasonForEditOutput;

				if (id.HasValue){
					getRiskChangeReasonForEditOutput = await _riskChangeReasonsAppService.GetRiskChangeReasonForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskChangeReasonForEditOutput = new GetRiskChangeReasonForEditOutput{
						RiskChangeReason = new CreateOrEditRiskChangeReasonDto()
					};
				}

				var viewModel = new CreateOrEditRiskChangeReasonModalViewModel()
				{
					RiskChangeReason = getRiskChangeReasonForEditOutput.RiskChangeReason,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewRiskChangeReasonModal(int id)
        {
			var getRiskChangeReasonForViewDto = await _riskChangeReasonsAppService.GetRiskChangeReasonForView(id);

            var model = new RiskChangeReasonViewModel()
            {
                RiskChangeReason = getRiskChangeReasonForViewDto.RiskChangeReason
            };

            return PartialView("_ViewRiskChangeReasonModal", model);
        }


    }
}