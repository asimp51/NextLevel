using Abp.Domain.Repositories;

using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;

using System.Threading.Tasks;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using GRC.Web.Areas.App.Models.IncidentInjuries;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;

namespace GRC.Web.Areas.App.Views.Incidents.Components.Injury
{
	public class InjuryViewComponent : GRCViewComponent
	{
		private readonly IIncidentInjuriesAppService _incidentInjuriesAppService;
        private readonly IIncidentsAppService _incidentsAppService;

        public InjuryViewComponent(IIncidentsAppService incidentsAppService,IIncidentInjuriesAppService incidentInjuriesAppService)
		{
			_incidentInjuriesAppService = incidentInjuriesAppService;
			_incidentsAppService = incidentsAppService;

        }
		public async Task<IViewComponentResult> InvokeAsync(int? id)
		{
			GetIncidentInjuryForEditOutput getIncidentInjuryForEditOutput;

			//if (id.HasValue)
			//{
			//	getIncidentInjuryForEditOutput = await _incidentInjuriesAppService.GetIncidentInjuryForEdit(new EntityDto { Id = (int)id });
			//}
			//else
			//{
				getIncidentInjuryForEditOutput = new GetIncidentInjuryForEditOutput
				{
					IncidentInjury = new CreateOrEditIncidentInjuryDto()
				};
			//}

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
				IncidentInjuryUserList = await _incidentsAppService.UserListWithDepartment(),
				IncidentInjuryOrganizationUnitList = await _incidentsAppService.GetAllOrganizationUnitForTableDropdown(),
				IncidentInjuryLTDesignationList = await _incidentInjuriesAppService.GetAllLTDesignationForTableDropdown(),
				IncidentInjuryBodyPartList = await _incidentInjuriesAppService.GetAllBodyPartForTableDropdown(),
				IncidentInjuryInjuryNatureList = await _incidentInjuriesAppService.GetAllInjuryNatureForTableDropdown(),
				IncidentInjuryIncidentTreatmentList = await _incidentInjuriesAppService.GetAllIncidentTreatmentForTableDropdown(),
				IncidentInjuryInjuryClassificationList = await _incidentInjuriesAppService.GetAllInjuryClassificationForTableDropdown(),
				IncidentInjuryIncidentList = await _incidentInjuriesAppService.GetAllIncidentForTableDropdown(),
			};



			return await Task.FromResult((IViewComponentResult)View(viewModel));
		}

	}


}
