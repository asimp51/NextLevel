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
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.Excel;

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
            List<CreateOrEditIncidentInjuryDto> getIncidentInjuryForEditOutput;

		    getIncidentInjuryForEditOutput = await _incidentInjuriesAppService.GetInjuries((int)id);
			

			var viewModel = new CreateOrEditIncidentInjuryViewModel()
			{
                IncidentInjuries = getIncidentInjuryForEditOutput,
                IncidentInjuryUserList = await _incidentsAppService.UserListWithDepartment(),
				IncidentInjuryOrganizationUnitList = await _incidentsAppService.GetAllOrganizationUnitForTableDropdown(),
				IncidentInjuryLTDesignationList = await _incidentInjuriesAppService.GetAllLTDesignationForTableDropdown(),
				IncidentInjuryBodyPartList = await _incidentInjuriesAppService.GetAllBodyPartForTableDropdown(),
				IncidentInjuryInjuryNatureList = await _incidentInjuriesAppService.GetAllInjuryNatureForTableDropdown(),
				IncidentInjuryIncidentTreatmentList = await _incidentInjuriesAppService.GetAllIncidentTreatmentForTableDropdown(),
				IncidentInjuryInjuryClassificationList = await _incidentInjuriesAppService.GetAllInjuryClassificationForTableDropdown(),
				//IncidentInjuryIncidentList = await _incidentInjuriesAppService.GetAllIncidentForTableDropdown(),
		        
            };



			return await Task.FromResult((IViewComponentResult)View(viewModel));
		}

	}


}
