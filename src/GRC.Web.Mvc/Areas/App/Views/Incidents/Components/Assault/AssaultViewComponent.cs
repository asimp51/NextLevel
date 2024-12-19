using Abp.Domain.Repositories;

using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;

using System.Threading.Tasks;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using GRC.Web.Areas.App.Models.IncidentAssaults;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Views.Incidents.Components.Assault
{
    public class AssaultViewComponent : GRCViewComponent
    {
        private readonly IIncidentAssaultsAppService _incidentAssaultsAppService;
        private readonly IIncidentsAppService _incidentsAppService;

        public AssaultViewComponent(IIncidentsAppService incidentsAppService,IIncidentAssaultsAppService incidentAssaultsAppService)
        {
			_incidentsAppService = incidentsAppService;
            _incidentAssaultsAppService = incidentAssaultsAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? id)
        {
            List<CreateOrEditIncidentAssaultDto> getIncidentAssaultForEditOutput;
            getIncidentAssaultForEditOutput = await _incidentAssaultsAppService.GetAssaults((int)id);

            //if (id.HasValue)
            //{
            //	getIncidentAssaultForEditOutput = await _incidentAssaultsAppService.GetIncidentAssaultForEdit(new EntityDto { Id = (int)id });
            //}
            //else
            //{
    //        getIncidentAssaultForEditOutput = new GetIncidentAssaultForEditOutput
				//{
				//	IncidentAssault = new CreateOrEditIncidentAssaultDto()
				//};
			//}

			var viewModel = new CreateOrEditIncidentAssaultViewModel()
			{
				IncidentAssaults = getIncidentAssaultForEditOutput,
				IncidentAssaultUserList = await _incidentsAppService.UserListWithDepartment(),
				IncidentAssaultOrganizationUnitList = await _incidentsAppService.GetAllOrganizationUnitForTableDropdown(),
			};


			return await Task.FromResult((IViewComponentResult)View(viewModel));
        }
  
    }


}
