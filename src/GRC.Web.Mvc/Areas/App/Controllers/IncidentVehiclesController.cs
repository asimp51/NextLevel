using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentVehicles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentVehicles)]
    public class IncidentVehiclesController : GRCControllerBase
    {
        private readonly IIncidentVehiclesAppService _incidentVehiclesAppService;

        public IncidentVehiclesController(IIncidentVehiclesAppService incidentVehiclesAppService)
        {
            _incidentVehiclesAppService = incidentVehiclesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentVehiclesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentVehicles_Create, AppPermissions.Pages_IncidentVehicles_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentVehicleForEditOutput getIncidentVehicleForEditOutput;

				if (id.HasValue){
					getIncidentVehicleForEditOutput = await _incidentVehiclesAppService.GetIncidentVehicleForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentVehicleForEditOutput = new GetIncidentVehicleForEditOutput{
						IncidentVehicle = new CreateOrEditIncidentVehicleDto()
					};
				}

				var viewModel = new CreateOrEditIncidentVehicleViewModel()
				{
					IncidentVehicle = getIncidentVehicleForEditOutput.IncidentVehicle,
					IncidentIncidentName = getIncidentVehicleForEditOutput.IncidentIncidentName,
					IncidentVehicleIncidentList = await _incidentVehiclesAppService.GetAllIncidentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentVehicle(int id)
        {
			var getIncidentVehicleForViewDto = await _incidentVehiclesAppService.GetIncidentVehicleForView(id);

            var model = new IncidentVehicleViewModel()
            {
                IncidentVehicle = getIncidentVehicleForViewDto.IncidentVehicle
                , IncidentIncidentName = getIncidentVehicleForViewDto.IncidentIncidentName 

            };

            return View(model);
        }


    }
}