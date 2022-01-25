using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentUnsafeConditions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafeConditions)]
    public class IncidentUnsafeConditionsController : GRCControllerBase
    {
        private readonly IIncidentUnsafeConditionsAppService _incidentUnsafeConditionsAppService;

        public IncidentUnsafeConditionsController(IIncidentUnsafeConditionsAppService incidentUnsafeConditionsAppService)
        {
            _incidentUnsafeConditionsAppService = incidentUnsafeConditionsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentUnsafeConditionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafeConditions_Create, AppPermissions.Pages_IncidentUnsafeConditions_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentUnsafeConditionForEditOutput getIncidentUnsafeConditionForEditOutput;

				if (id.HasValue){
					getIncidentUnsafeConditionForEditOutput = await _incidentUnsafeConditionsAppService.GetIncidentUnsafeConditionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentUnsafeConditionForEditOutput = new GetIncidentUnsafeConditionForEditOutput{
						IncidentUnsafeCondition = new CreateOrEditIncidentUnsafeConditionDto()
					};
				}

				var viewModel = new CreateOrEditIncidentUnsafeConditionModalViewModel()
				{
					IncidentUnsafeCondition = getIncidentUnsafeConditionForEditOutput.IncidentUnsafeCondition,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentUnsafeConditionModal(int id)
        {
			var getIncidentUnsafeConditionForViewDto = await _incidentUnsafeConditionsAppService.GetIncidentUnsafeConditionForView(id);

            var model = new IncidentUnsafeConditionViewModel()
            {
                IncidentUnsafeCondition = getIncidentUnsafeConditionForViewDto.IncidentUnsafeCondition
            };

            return PartialView("_ViewIncidentUnsafeConditionModal", model);
        }


    }
}