using Abp.Domain.Repositories;

using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;

using System.Threading.Tasks;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using GRC.Web.Areas.App.Models.IncidentVehicles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;

namespace GRC.Web.Areas.App.Views.Incidents.Components.Transportation
{
	public class TransportationViewComponent : GRCViewComponent
	{
		private readonly IIncidentVehiclesAppService _incidentVehiclesAppService;

		public TransportationViewComponent(IIncidentVehiclesAppService incidentVehiclesAppService)
		{
			_incidentVehiclesAppService = incidentVehiclesAppService;
		}
		public async Task<IViewComponentResult> InvokeAsync(int? id)
		{
			GetIncidentVehicleForEditOutput getIncidentVehicleForEditOutput;

			//if (id.HasValue)
			//{
			//	getIncidentVehicleForEditOutput = await _incidentVehiclesAppService.GetIncidentVehicleForEdit(new EntityDto { Id = (int)id });
			//}
			//else
			//{
				getIncidentVehicleForEditOutput = new GetIncidentVehicleForEditOutput
				{
					IncidentVehicle = new CreateOrEditIncidentVehicleDto()
				};
			//}

			var viewModel = new CreateOrEditIncidentVehicleViewModel()
			{
				IncidentVehicle = getIncidentVehicleForEditOutput.IncidentVehicle,
				IncidentIncidentName = getIncidentVehicleForEditOutput.IncidentIncidentName,
				IncidentVehicleIncidentList = await _incidentVehiclesAppService.GetAllIncidentForTableDropdown(),
			};



			return await Task.FromResult((IViewComponentResult)View(viewModel));
		}

	}


}
