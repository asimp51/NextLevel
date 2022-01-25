using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentUnsafeWorkplaces;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces)]
    public class IncidentUnsafeWorkplacesController : GRCControllerBase
    {
        private readonly IIncidentUnsafeWorkplacesAppService _incidentUnsafeWorkplacesAppService;

        public IncidentUnsafeWorkplacesController(IIncidentUnsafeWorkplacesAppService incidentUnsafeWorkplacesAppService)
        {
            _incidentUnsafeWorkplacesAppService = incidentUnsafeWorkplacesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentUnsafeWorkplacesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces_Create, AppPermissions.Pages_IncidentUnsafeWorkplaces_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentUnsafeWorkplaceForEditOutput getIncidentUnsafeWorkplaceForEditOutput;

				if (id.HasValue){
					getIncidentUnsafeWorkplaceForEditOutput = await _incidentUnsafeWorkplacesAppService.GetIncidentUnsafeWorkplaceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentUnsafeWorkplaceForEditOutput = new GetIncidentUnsafeWorkplaceForEditOutput{
						IncidentUnsafeWorkplace = new CreateOrEditIncidentUnsafeWorkplaceDto()
					};
				}

				var viewModel = new CreateOrEditIncidentUnsafeWorkplaceViewModel()
				{
					IncidentUnsafeWorkplace = getIncidentUnsafeWorkplaceForEditOutput.IncidentUnsafeWorkplace,
					IncidentIncidentName = getIncidentUnsafeWorkplaceForEditOutput.IncidentIncidentName,
					IncidentUnsafeConditionName = getIncidentUnsafeWorkplaceForEditOutput.IncidentUnsafeConditionName,
					IncidentUnsafeWorkplaceIncidentList = await _incidentUnsafeWorkplacesAppService.GetAllIncidentForTableDropdown(),
					IncidentUnsafeWorkplaceIncidentUnsafeConditionList = await _incidentUnsafeWorkplacesAppService.GetAllIncidentUnsafeConditionForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentUnsafeWorkplace(int id)
        {
			var getIncidentUnsafeWorkplaceForViewDto = await _incidentUnsafeWorkplacesAppService.GetIncidentUnsafeWorkplaceForView(id);

            var model = new IncidentUnsafeWorkplaceViewModel()
            {
                IncidentUnsafeWorkplace = getIncidentUnsafeWorkplaceForViewDto.IncidentUnsafeWorkplace
                , IncidentIncidentName = getIncidentUnsafeWorkplaceForViewDto.IncidentIncidentName 

                , IncidentUnsafeConditionName = getIncidentUnsafeWorkplaceForViewDto.IncidentUnsafeConditionName 

            };

            return View(model);
        }


    }
}