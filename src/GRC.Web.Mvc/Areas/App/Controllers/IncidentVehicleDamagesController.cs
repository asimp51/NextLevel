using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentVehicleDamages;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentVehicleDamages)]
    public class IncidentVehicleDamagesController : GRCControllerBase
    {
        private readonly IIncidentVehicleDamagesAppService _incidentVehicleDamagesAppService;

        public IncidentVehicleDamagesController(IIncidentVehicleDamagesAppService incidentVehicleDamagesAppService)
        {
            _incidentVehicleDamagesAppService = incidentVehicleDamagesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentVehicleDamagesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentVehicleDamages_Create, AppPermissions.Pages_IncidentVehicleDamages_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentVehicleDamageForEditOutput getIncidentVehicleDamageForEditOutput;

				if (id.HasValue){
					getIncidentVehicleDamageForEditOutput = await _incidentVehicleDamagesAppService.GetIncidentVehicleDamageForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentVehicleDamageForEditOutput = new GetIncidentVehicleDamageForEditOutput{
						IncidentVehicleDamage = new CreateOrEditIncidentVehicleDamageDto()
					};
				}

				var viewModel = new CreateOrEditIncidentVehicleDamageViewModel()
				{
					IncidentVehicleDamage = getIncidentVehicleDamageForEditOutput.IncidentVehicleDamage,
					IncidentVehicleVehicleModel = getIncidentVehicleDamageForEditOutput.IncidentVehicleVehicleModel,
					IncidentVehicleDamageIncidentVehicleList = await _incidentVehicleDamagesAppService.GetAllIncidentVehicleForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentVehicleDamage(int id)
        {
			var getIncidentVehicleDamageForViewDto = await _incidentVehicleDamagesAppService.GetIncidentVehicleDamageForView(id);

            var model = new IncidentVehicleDamageViewModel()
            {
                IncidentVehicleDamage = getIncidentVehicleDamageForViewDto.IncidentVehicleDamage
                , IncidentVehicleVehicleModel = getIncidentVehicleDamageForViewDto.IncidentVehicleVehicleModel 

            };

            return View(model);
        }


    }
}