using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentClassifications;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentClassifications)]
    public class IncidentClassificationsController : GRCControllerBase
    {
        private readonly IIncidentClassificationsAppService _incidentClassificationsAppService;

        public IncidentClassificationsController(IIncidentClassificationsAppService incidentClassificationsAppService)
        {
            _incidentClassificationsAppService = incidentClassificationsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentClassificationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentClassifications_Create, AppPermissions.Pages_IncidentClassifications_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentClassificationForEditOutput getIncidentClassificationForEditOutput;

				if (id.HasValue){
					getIncidentClassificationForEditOutput = await _incidentClassificationsAppService.GetIncidentClassificationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentClassificationForEditOutput = new GetIncidentClassificationForEditOutput{
						IncidentClassification = new CreateOrEditIncidentClassificationDto()
					};
				}

				var viewModel = new CreateOrEditIncidentClassificationModalViewModel()
				{
					IncidentClassification = getIncidentClassificationForEditOutput.IncidentClassification,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentClassificationModal(int id)
        {
			var getIncidentClassificationForViewDto = await _incidentClassificationsAppService.GetIncidentClassificationForView(id);

            var model = new IncidentClassificationViewModel()
            {
                IncidentClassification = getIncidentClassificationForViewDto.IncidentClassification
            };

            return PartialView("_ViewIncidentClassificationModal", model);
        }


    }
}