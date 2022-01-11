using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentCosts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentCosts)]
    public class IncidentCostsController : GRCControllerBase
    {
        private readonly IIncidentCostsAppService _incidentCostsAppService;

        public IncidentCostsController(IIncidentCostsAppService incidentCostsAppService)
        {
            _incidentCostsAppService = incidentCostsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentCostsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentCosts_Create, AppPermissions.Pages_IncidentCosts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentCostForEditOutput getIncidentCostForEditOutput;

				if (id.HasValue){
					getIncidentCostForEditOutput = await _incidentCostsAppService.GetIncidentCostForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentCostForEditOutput = new GetIncidentCostForEditOutput{
						IncidentCost = new CreateOrEditIncidentCostDto()
					};
				}

				var viewModel = new CreateOrEditIncidentCostModalViewModel()
				{
					IncidentCost = getIncidentCostForEditOutput.IncidentCost,
					Countrycurrency_name = getIncidentCostForEditOutput.Countrycurrency_name,
					IncidentCostCountryList = await _incidentCostsAppService.GetAllCountryForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentCostModal(int id)
        {
			var getIncidentCostForViewDto = await _incidentCostsAppService.GetIncidentCostForView(id);

            var model = new IncidentCostViewModel()
            {
                IncidentCost = getIncidentCostForViewDto.IncidentCost
                , Countrycurrency_name = getIncidentCostForViewDto.Countrycurrency_name 

            };

            return PartialView("_ViewIncidentCostModal", model);
        }


    }
}