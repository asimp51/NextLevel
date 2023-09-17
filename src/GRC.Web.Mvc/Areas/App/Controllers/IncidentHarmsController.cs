using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentHarms;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class IncidentHarmsController : GRCControllerBase
    {
        private readonly IIncidentHarmsAppService _incidentHarmsAppService;

        public IncidentHarmsController(IIncidentHarmsAppService incidentHarmsAppService)
        {
            _incidentHarmsAppService = incidentHarmsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentHarmsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentHarmForEditOutput getIncidentHarmForEditOutput;

				if (id.HasValue){
					getIncidentHarmForEditOutput = await _incidentHarmsAppService.GetIncidentHarmForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentHarmForEditOutput = new GetIncidentHarmForEditOutput{
						IncidentHarm = new CreateOrEditIncidentHarmDto()
					};
				}

				var viewModel = new CreateOrEditIncidentHarmViewModel()
				{
					IncidentHarm = getIncidentHarmForEditOutput.IncidentHarm,
					IncidentIncidentName = getIncidentHarmForEditOutput.IncidentIncidentName,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentHarm(int id)
        {
			var getIncidentHarmForViewDto = await _incidentHarmsAppService.GetIncidentHarmForView(id);

            var model = new IncidentHarmViewModel()
            {
                IncidentHarm = getIncidentHarmForViewDto.IncidentHarm
                , IncidentIncidentName = getIncidentHarmForViewDto.IncidentIncidentName 

            };

            return View(model);
        }

        public PartialViewResult IncidentLookupTableModal(int? id, string displayName)
        {
            var viewModel = new IncidentHarmIncidentLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_IncidentHarmIncidentLookupTableModal", viewModel);
        }

    }
}