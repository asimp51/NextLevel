using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentAnalysises;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inpection;
using GRC.Inpection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentAnalysises)]
    public class IncidentAnalysisesController : GRCControllerBase
    {
        private readonly IIncidentAnalysisesAppService _incidentAnalysisesAppService;

        public IncidentAnalysisesController(IIncidentAnalysisesAppService incidentAnalysisesAppService)
        {
            _incidentAnalysisesAppService = incidentAnalysisesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentAnalysisesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentAnalysises_Create, AppPermissions.Pages_IncidentAnalysises_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentAnalysisForEditOutput getIncidentAnalysisForEditOutput;

				if (id.HasValue){
					getIncidentAnalysisForEditOutput = await _incidentAnalysisesAppService.GetIncidentAnalysisForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentAnalysisForEditOutput = new GetIncidentAnalysisForEditOutput{
						IncidentAnalysis = new CreateOrEditIncidentAnalysisDto()
					};
				}

				var viewModel = new CreateOrEditIncidentAnalysisModalViewModel()
				{
					IncidentAnalysis = getIncidentAnalysisForEditOutput.IncidentAnalysis,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentAnalysisModal(int id)
        {
			var getIncidentAnalysisForViewDto = await _incidentAnalysisesAppService.GetIncidentAnalysisForView(id);

            var model = new IncidentAnalysisViewModel()
            {
                IncidentAnalysis = getIncidentAnalysisForViewDto.IncidentAnalysis
            };

            return PartialView("_ViewIncidentAnalysisModal", model);
        }


    }
}