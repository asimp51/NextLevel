using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Incidents;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
    public class IncidentsController : GRCControllerBase
    {
        private readonly IIncidentsAppService _incidentsAppService;

        public IncidentsController(IIncidentsAppService incidentsAppService)
        {
            _incidentsAppService = incidentsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }
		public ActionResult Setup()
		{

			var model = new IncidentsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentForEditOutput getIncidentForEditOutput;

				if (id.HasValue){
					getIncidentForEditOutput = await _incidentsAppService.GetIncidentForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentForEditOutput = new GetIncidentForEditOutput{
						Incident = new CreateOrEditIncidentDto()
					};
				getIncidentForEditOutput.Incident.DueDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditIncidentViewModel()
				{
					Incident = getIncidentForEditOutput.Incident,
					UserName = getIncidentForEditOutput.UserName,
					IncidentCategoryCategoryName = getIncidentForEditOutput.IncidentCategoryCategoryName,
					IncidentUserList = await _incidentsAppService.GetAllUserForTableDropdown(),
					IncidentIncidentCategoryList = await _incidentsAppService.GetAllIncidentCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}


		public async Task<PartialViewResult> CreateModal()
		{
			GetIncidentForEditOutput getIncidentForEditOutput;


			getIncidentForEditOutput = new GetIncidentForEditOutput
			{
				Incident = new CreateOrEditIncidentDto()
			};
			getIncidentForEditOutput.Incident.DueDate = DateTime.Now;

			var viewModel = new CreateOrEditIncidentViewModel()
			{
				Incident = getIncidentForEditOutput.Incident,
				//UserName = getIncidentForEditOutput.UserName,
				IncidentCategoryCategoryName = getIncidentForEditOutput.IncidentCategoryCategoryName,
				//IncidentUserList = await _incidentsAppService.GetAllUserForTableDropdown(),
				IncidentIncidentCategoryList = await _incidentsAppService.GetAllIncidentCategoryForTableDropdown(),
			};

			return PartialView("CreateModal", viewModel);
		}


		public async Task<ActionResult> ViewIncident(int id)
        {
			var getIncidentForViewDto = await _incidentsAppService.GetIncidentForView(id);

            var model = new IncidentViewModel()
            {
                Incident = getIncidentForViewDto.Incident
                , UserName = getIncidentForViewDto.UserName 

                , IncidentCategoryCategoryName = getIncidentForViewDto.IncidentCategoryCategoryName 

            };

            return View(model);
        }


    }
}