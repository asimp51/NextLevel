using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentInjuries;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentInjuries)]
    public class IncidentInjuriesController : GRCControllerBase
    {
        private readonly IIncidentInjuriesAppService _incidentInjuriesAppService;

        public IncidentInjuriesController(IIncidentInjuriesAppService incidentInjuriesAppService)
        {
            _incidentInjuriesAppService = incidentInjuriesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentInjuriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentInjuries_Create, AppPermissions.Pages_IncidentInjuries_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentInjuryForEditOutput getIncidentInjuryForEditOutput;

				if (id.HasValue){
					getIncidentInjuryForEditOutput = await _incidentInjuriesAppService.GetIncidentInjuryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentInjuryForEditOutput = new GetIncidentInjuryForEditOutput{
						IncidentInjury = new CreateOrEditIncidentInjuryDto()
					};
				}

				var viewModel = new CreateOrEditIncidentInjuryViewModel()
				{
					IncidentInjury = getIncidentInjuryForEditOutput.IncidentInjury,
					UserName = getIncidentInjuryForEditOutput.UserName,
					OrganizationUnitDisplayName = getIncidentInjuryForEditOutput.OrganizationUnitDisplayName,
					LTDesignationDesignationTitle = getIncidentInjuryForEditOutput.LTDesignationDesignationTitle,
					BodyPartBodyName = getIncidentInjuryForEditOutput.BodyPartBodyName,
					InjuryNatureInjuryNatureName = getIncidentInjuryForEditOutput.InjuryNatureInjuryNatureName,
					IncidentTreatmentName = getIncidentInjuryForEditOutput.IncidentTreatmentName,
					InjuryClassificationName = getIncidentInjuryForEditOutput.InjuryClassificationName,
					IncidentIncidentName = getIncidentInjuryForEditOutput.IncidentIncidentName,
					IncidentInjuryUserList = await _incidentInjuriesAppService.GetAllUserForTableDropdown(),
					IncidentInjuryOrganizationUnitList = await _incidentInjuriesAppService.GetAllOrganizationUnitForTableDropdown(),
					IncidentInjuryLTDesignationList = await _incidentInjuriesAppService.GetAllLTDesignationForTableDropdown(),
					IncidentInjuryBodyPartList = await _incidentInjuriesAppService.GetAllBodyPartForTableDropdown(),
					IncidentInjuryInjuryNatureList = await _incidentInjuriesAppService.GetAllInjuryNatureForTableDropdown(),
					IncidentInjuryIncidentTreatmentList = await _incidentInjuriesAppService.GetAllIncidentTreatmentForTableDropdown(),
					IncidentInjuryInjuryClassificationList = await _incidentInjuriesAppService.GetAllInjuryClassificationForTableDropdown(),
					IncidentInjuryIncidentList = await _incidentInjuriesAppService.GetAllIncidentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentInjury(int id)
        {
			var getIncidentInjuryForViewDto = await _incidentInjuriesAppService.GetIncidentInjuryForView(id);

            var model = new IncidentInjuryViewModel()
            {
                IncidentInjury = getIncidentInjuryForViewDto.IncidentInjury
                , UserName = getIncidentInjuryForViewDto.UserName 

                , OrganizationUnitDisplayName = getIncidentInjuryForViewDto.OrganizationUnitDisplayName 

                , LTDesignationDesignationTitle = getIncidentInjuryForViewDto.LTDesignationDesignationTitle 

                , BodyPartBodyName = getIncidentInjuryForViewDto.BodyPartBodyName 

                , InjuryNatureInjuryNatureName = getIncidentInjuryForViewDto.InjuryNatureInjuryNatureName 

                , IncidentTreatmentName = getIncidentInjuryForViewDto.IncidentTreatmentName 

                , InjuryClassificationName = getIncidentInjuryForViewDto.InjuryClassificationName 

                , IncidentIncidentName = getIncidentInjuryForViewDto.IncidentIncidentName 

            };

            return View(model);
        }


    }
}