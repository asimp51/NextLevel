using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentTreatments;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentTreatments)]
    public class IncidentTreatmentsController : GRCControllerBase
    {
        private readonly IIncidentTreatmentsAppService _incidentTreatmentsAppService;

        public IncidentTreatmentsController(IIncidentTreatmentsAppService incidentTreatmentsAppService)
        {
            _incidentTreatmentsAppService = incidentTreatmentsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentTreatmentsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentTreatments_Create, AppPermissions.Pages_IncidentTreatments_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentTreatmentForEditOutput getIncidentTreatmentForEditOutput;

				if (id.HasValue){
					getIncidentTreatmentForEditOutput = await _incidentTreatmentsAppService.GetIncidentTreatmentForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentTreatmentForEditOutput = new GetIncidentTreatmentForEditOutput{
						IncidentTreatment = new CreateOrEditIncidentTreatmentDto()
					};
				}

				var viewModel = new CreateOrEditIncidentTreatmentModalViewModel()
				{
					IncidentTreatment = getIncidentTreatmentForEditOutput.IncidentTreatment,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentTreatmentModal(int id)
        {
			var getIncidentTreatmentForViewDto = await _incidentTreatmentsAppService.GetIncidentTreatmentForView(id);

            var model = new IncidentTreatmentViewModel()
            {
                IncidentTreatment = getIncidentTreatmentForViewDto.IncidentTreatment
            };

            return PartialView("_ViewIncidentTreatmentModal", model);
        }


    }
}