using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentInjusryBodyParts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts)]
    public class IncidentInjusryBodyPartsController : GRCControllerBase
    {
        private readonly IIncidentInjusryBodyPartsAppService _incidentInjusryBodyPartsAppService;

        public IncidentInjusryBodyPartsController(IIncidentInjusryBodyPartsAppService incidentInjusryBodyPartsAppService)
        {
            _incidentInjusryBodyPartsAppService = incidentInjusryBodyPartsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentInjusryBodyPartsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts_Create, AppPermissions.Pages_IncidentInjusryBodyParts_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentInjusryBodyPartForEditOutput getIncidentInjusryBodyPartForEditOutput;

				if (id.HasValue){
					getIncidentInjusryBodyPartForEditOutput = await _incidentInjusryBodyPartsAppService.GetIncidentInjusryBodyPartForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentInjusryBodyPartForEditOutput = new GetIncidentInjusryBodyPartForEditOutput{
						IncidentInjusryBodyPart = new CreateOrEditIncidentInjusryBodyPartDto()
					};
				}

				var viewModel = new CreateOrEditIncidentInjusryBodyPartViewModel()
				{
					IncidentInjusryBodyPart = getIncidentInjusryBodyPartForEditOutput.IncidentInjusryBodyPart,
					IncidentInjuryDescription = getIncidentInjusryBodyPartForEditOutput.IncidentInjuryDescription,
					BodyPartBodyName = getIncidentInjusryBodyPartForEditOutput.BodyPartBodyName,
					IncidentInjusryBodyPartIncidentInjuryList = await _incidentInjusryBodyPartsAppService.GetAllIncidentInjuryForTableDropdown(),
					IncidentInjusryBodyPartBodyPartList = await _incidentInjusryBodyPartsAppService.GetAllBodyPartForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentInjusryBodyPart(int id)
        {
			var getIncidentInjusryBodyPartForViewDto = await _incidentInjusryBodyPartsAppService.GetIncidentInjusryBodyPartForView(id);

            var model = new IncidentInjusryBodyPartViewModel()
            {
                IncidentInjusryBodyPart = getIncidentInjusryBodyPartForViewDto.IncidentInjusryBodyPart
                , IncidentInjuryDescription = getIncidentInjusryBodyPartForViewDto.IncidentInjuryDescription 

                , BodyPartBodyName = getIncidentInjusryBodyPartForViewDto.BodyPartBodyName 

            };

            return View(model);
        }


    }
}