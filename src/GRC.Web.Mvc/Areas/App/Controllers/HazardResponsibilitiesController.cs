using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.HazardResponsibilities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_HazardResponsibilities)]
    public class HazardResponsibilitiesController : GRCControllerBase
    {
        private readonly IHazardResponsibilitiesAppService _hazardResponsibilitiesAppService;

        public HazardResponsibilitiesController(IHazardResponsibilitiesAppService hazardResponsibilitiesAppService)
        {
            _hazardResponsibilitiesAppService = hazardResponsibilitiesAppService;
        }

        public ActionResult Index()
        {
            var model = new HazardResponsibilitiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_HazardResponsibilities_Create, AppPermissions.Pages_HazardResponsibilities_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetHazardResponsibilityForEditOutput getHazardResponsibilityForEditOutput;

				if (id.HasValue){
					getHazardResponsibilityForEditOutput = await _hazardResponsibilitiesAppService.GetHazardResponsibilityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getHazardResponsibilityForEditOutput = new GetHazardResponsibilityForEditOutput{
						HazardResponsibility = new CreateOrEditHazardResponsibilityDto()
					};
				}

				var viewModel = new CreateOrEditHazardResponsibilityViewModel()
				{
					HazardResponsibility = getHazardResponsibilityForEditOutput.HazardResponsibility,
					RiskHazardDescription = getHazardResponsibilityForEditOutput.RiskHazardDescription,
					UserName = getHazardResponsibilityForEditOutput.UserName,
					HazardResponsibilityRiskHazardList = await _hazardResponsibilitiesAppService.GetAllRiskHazardForTableDropdown(),
					HazardResponsibilityUserList = await _hazardResponsibilitiesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewHazardResponsibility(int id)
        {
			var getHazardResponsibilityForViewDto = await _hazardResponsibilitiesAppService.GetHazardResponsibilityForView(id);

            var model = new HazardResponsibilityViewModel()
            {
                HazardResponsibility = getHazardResponsibilityForViewDto.HazardResponsibility
                , RiskHazardDescription = getHazardResponsibilityForViewDto.RiskHazardDescription 

                , UserName = getHazardResponsibilityForViewDto.UserName 

            };

            return View(model);
        }


    }
}