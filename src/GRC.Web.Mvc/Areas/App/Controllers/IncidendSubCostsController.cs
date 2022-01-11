using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidendSubCosts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidendSubCosts)]
    public class IncidendSubCostsController : GRCControllerBase
    {
        private readonly IIncidendSubCostsAppService _incidendSubCostsAppService;

        public IncidendSubCostsController(IIncidendSubCostsAppService incidendSubCostsAppService)
        {
            _incidendSubCostsAppService = incidendSubCostsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidendSubCostsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidendSubCosts_Create, AppPermissions.Pages_IncidendSubCosts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidendSubCostForEditOutput getIncidendSubCostForEditOutput;

				if (id.HasValue){
					getIncidendSubCostForEditOutput = await _incidendSubCostsAppService.GetIncidendSubCostForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidendSubCostForEditOutput = new GetIncidendSubCostForEditOutput{
						IncidendSubCost = new CreateOrEditIncidendSubCostDto()
					};
				}

				var viewModel = new CreateOrEditIncidendSubCostModalViewModel()
				{
					IncidendSubCost = getIncidendSubCostForEditOutput.IncidendSubCost,
					IncidentCostHeadHeadName = getIncidendSubCostForEditOutput.IncidentCostHeadHeadName,
					IncidendSubCostIncidentCostHeadList = await _incidendSubCostsAppService.GetAllIncidentCostHeadForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidendSubCostModal(int id)
        {
			var getIncidendSubCostForViewDto = await _incidendSubCostsAppService.GetIncidendSubCostForView(id);

            var model = new IncidendSubCostViewModel()
            {
                IncidendSubCost = getIncidendSubCostForViewDto.IncidendSubCost
                , IncidentCostHeadHeadName = getIncidendSubCostForViewDto.IncidentCostHeadHeadName 

            };

            return PartialView("_ViewIncidendSubCostModal", model);
        }


    }
}