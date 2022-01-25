using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentInjuryTreatments;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentInjuryTreatments)]
    public class IncidentInjuryTreatmentsController : GRCControllerBase
    {
        private readonly IIncidentInjuryTreatmentsAppService _incidentInjuryTreatmentsAppService;

        public IncidentInjuryTreatmentsController(IIncidentInjuryTreatmentsAppService incidentInjuryTreatmentsAppService)
        {
            _incidentInjuryTreatmentsAppService = incidentInjuryTreatmentsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentInjuryTreatmentsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentInjuryTreatments_Create, AppPermissions.Pages_IncidentInjuryTreatments_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentInjuryTreatmentForEditOutput getIncidentInjuryTreatmentForEditOutput;

				if (id.HasValue){
					getIncidentInjuryTreatmentForEditOutput = await _incidentInjuryTreatmentsAppService.GetIncidentInjuryTreatmentForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentInjuryTreatmentForEditOutput = new GetIncidentInjuryTreatmentForEditOutput{
						IncidentInjuryTreatment = new CreateOrEditIncidentInjuryTreatmentDto()
					};
				}

				var viewModel = new CreateOrEditIncidentInjuryTreatmentViewModel()
				{
					IncidentInjuryTreatment = getIncidentInjuryTreatmentForEditOutput.IncidentInjuryTreatment,
					IncidentInjuryEmployeeName = getIncidentInjuryTreatmentForEditOutput.IncidentInjuryEmployeeName,
					IncidentTreatmentName = getIncidentInjuryTreatmentForEditOutput.IncidentTreatmentName,
					IncidentInjuryTreatmentIncidentInjuryList = await _incidentInjuryTreatmentsAppService.GetAllIncidentInjuryForTableDropdown(),
					IncidentInjuryTreatmentIncidentTreatmentList = await _incidentInjuryTreatmentsAppService.GetAllIncidentTreatmentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentInjuryTreatment(int id)
        {
			var getIncidentInjuryTreatmentForViewDto = await _incidentInjuryTreatmentsAppService.GetIncidentInjuryTreatmentForView(id);

            var model = new IncidentInjuryTreatmentViewModel()
            {
                IncidentInjuryTreatment = getIncidentInjuryTreatmentForViewDto.IncidentInjuryTreatment
                , IncidentInjuryEmployeeName = getIncidentInjuryTreatmentForViewDto.IncidentInjuryEmployeeName 

                , IncidentTreatmentName = getIncidentInjuryTreatmentForViewDto.IncidentTreatmentName 

            };

            return View(model);
        }


    }
}