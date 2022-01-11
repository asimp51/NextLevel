using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentOtherCosts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentOtherCosts)]
    public class IncidentOtherCostsController : GRCControllerBase
    {
        private readonly IIncidentOtherCostsAppService _incidentOtherCostsAppService;

        public IncidentOtherCostsController(IIncidentOtherCostsAppService incidentOtherCostsAppService)
        {
            _incidentOtherCostsAppService = incidentOtherCostsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentOtherCostsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentOtherCosts_Create, AppPermissions.Pages_IncidentOtherCosts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentOtherCostForEditOutput getIncidentOtherCostForEditOutput;

				if (id.HasValue){
					getIncidentOtherCostForEditOutput = await _incidentOtherCostsAppService.GetIncidentOtherCostForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentOtherCostForEditOutput = new GetIncidentOtherCostForEditOutput{
						IncidentOtherCost = new CreateOrEditIncidentOtherCostDto()
					};
				}

				var viewModel = new CreateOrEditIncidentOtherCostModalViewModel()
				{
					IncidentOtherCost = getIncidentOtherCostForEditOutput.IncidentOtherCost,
					IncidentCostHeadHeadName = getIncidentOtherCostForEditOutput.IncidentCostHeadHeadName,
					IncidentOtherCostIncidentCostHeadList = await _incidentOtherCostsAppService.GetAllIncidentCostHeadForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentOtherCostModal(int id)
        {
			var getIncidentOtherCostForViewDto = await _incidentOtherCostsAppService.GetIncidentOtherCostForView(id);

            var model = new IncidentOtherCostViewModel()
            {
                IncidentOtherCost = getIncidentOtherCostForViewDto.IncidentOtherCost
                , IncidentCostHeadHeadName = getIncidentOtherCostForViewDto.IncidentCostHeadHeadName 

            };

            return PartialView("_ViewIncidentOtherCostModal", model);
        }


    }
}