using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentPreventions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentPreventions)]
    public class IncidentPreventionsController : GRCControllerBase
    {
        private readonly IIncidentPreventionsAppService _incidentPreventionsAppService;

        public IncidentPreventionsController(IIncidentPreventionsAppService incidentPreventionsAppService)
        {
            _incidentPreventionsAppService = incidentPreventionsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentPreventionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentPreventions_Create, AppPermissions.Pages_IncidentPreventions_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentPreventionForEditOutput getIncidentPreventionForEditOutput;

				if (id.HasValue){
					getIncidentPreventionForEditOutput = await _incidentPreventionsAppService.GetIncidentPreventionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentPreventionForEditOutput = new GetIncidentPreventionForEditOutput{
						IncidentPrevention = new CreateOrEditIncidentPreventionDto()
					};
				}

				var viewModel = new CreateOrEditIncidentPreventionModalViewModel()
				{
					IncidentPrevention = getIncidentPreventionForEditOutput.IncidentPrevention,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentPreventionModal(int id)
        {
			var getIncidentPreventionForViewDto = await _incidentPreventionsAppService.GetIncidentPreventionForView(id);

            var model = new IncidentPreventionViewModel()
            {
                IncidentPrevention = getIncidentPreventionForViewDto.IncidentPrevention
            };

            return PartialView("_ViewIncidentPreventionModal", model);
        }


    }
}