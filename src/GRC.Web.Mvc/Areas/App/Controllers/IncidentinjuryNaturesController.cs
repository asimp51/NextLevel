using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentinjuryNatures;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentinjuryNatures)]
    public class IncidentinjuryNaturesController : GRCControllerBase
    {
        private readonly IIncidentinjuryNaturesAppService _incidentinjuryNaturesAppService;

        public IncidentinjuryNaturesController(IIncidentinjuryNaturesAppService incidentinjuryNaturesAppService)
        {
            _incidentinjuryNaturesAppService = incidentinjuryNaturesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentinjuryNaturesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentinjuryNatures_Create, AppPermissions.Pages_IncidentinjuryNatures_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentinjuryNatureForEditOutput getIncidentinjuryNatureForEditOutput;

				if (id.HasValue){
					getIncidentinjuryNatureForEditOutput = await _incidentinjuryNaturesAppService.GetIncidentinjuryNatureForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentinjuryNatureForEditOutput = new GetIncidentinjuryNatureForEditOutput{
						IncidentinjuryNature = new CreateOrEditIncidentinjuryNatureDto()
					};
				}

				var viewModel = new CreateOrEditIncidentinjuryNatureViewModel()
				{
					IncidentinjuryNature = getIncidentinjuryNatureForEditOutput.IncidentinjuryNature,
					InjuryNatureInjuryNatureName = getIncidentinjuryNatureForEditOutput.InjuryNatureInjuryNatureName,
					IncidentInjuryEmployeeName = getIncidentinjuryNatureForEditOutput.IncidentInjuryEmployeeName,
					IncidentinjuryNatureInjuryNatureList = await _incidentinjuryNaturesAppService.GetAllInjuryNatureForTableDropdown(),
					IncidentinjuryNatureIncidentInjuryList = await _incidentinjuryNaturesAppService.GetAllIncidentInjuryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentinjuryNature(int id)
        {
			var getIncidentinjuryNatureForViewDto = await _incidentinjuryNaturesAppService.GetIncidentinjuryNatureForView(id);

            var model = new IncidentinjuryNatureViewModel()
            {
                IncidentinjuryNature = getIncidentinjuryNatureForViewDto.IncidentinjuryNature
                , InjuryNatureInjuryNatureName = getIncidentinjuryNatureForViewDto.InjuryNatureInjuryNatureName 

                , IncidentInjuryEmployeeName = getIncidentinjuryNatureForViewDto.IncidentInjuryEmployeeName 

            };

            return View(model);
        }


    }
}