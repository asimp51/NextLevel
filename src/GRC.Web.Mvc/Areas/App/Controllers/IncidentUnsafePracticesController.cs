using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentUnsafePractices;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafePractices)]
    public class IncidentUnsafePracticesController : GRCControllerBase
    {
        private readonly IIncidentUnsafePracticesAppService _incidentUnsafePracticesAppService;

        public IncidentUnsafePracticesController(IIncidentUnsafePracticesAppService incidentUnsafePracticesAppService)
        {
            _incidentUnsafePracticesAppService = incidentUnsafePracticesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentUnsafePracticesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafePractices_Create, AppPermissions.Pages_IncidentUnsafePractices_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentUnsafePracticeForEditOutput getIncidentUnsafePracticeForEditOutput;

				if (id.HasValue){
					getIncidentUnsafePracticeForEditOutput = await _incidentUnsafePracticesAppService.GetIncidentUnsafePracticeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentUnsafePracticeForEditOutput = new GetIncidentUnsafePracticeForEditOutput{
						IncidentUnsafePractice = new CreateOrEditIncidentUnsafePracticeDto()
					};
				}

				var viewModel = new CreateOrEditIncidentUnsafePracticeViewModel()
				{
					IncidentUnsafePractice = getIncidentUnsafePracticeForEditOutput.IncidentUnsafePractice,
					IncidentIncidentName = getIncidentUnsafePracticeForEditOutput.IncidentIncidentName,
					IncidentUnsafePeopleName = getIncidentUnsafePracticeForEditOutput.IncidentUnsafePeopleName,
					IncidentUnsafePracticeIncidentList = await _incidentUnsafePracticesAppService.GetAllIncidentForTableDropdown(),
					IncidentUnsafePracticeIncidentUnsafePeopleList = await _incidentUnsafePracticesAppService.GetAllIncidentUnsafePeopleForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentUnsafePractice(int id)
        {
			var getIncidentUnsafePracticeForViewDto = await _incidentUnsafePracticesAppService.GetIncidentUnsafePracticeForView(id);

            var model = new IncidentUnsafePracticeViewModel()
            {
                IncidentUnsafePractice = getIncidentUnsafePracticeForViewDto.IncidentUnsafePractice
                , IncidentIncidentName = getIncidentUnsafePracticeForViewDto.IncidentIncidentName 

                , IncidentUnsafePeopleName = getIncidentUnsafePracticeForViewDto.IncidentUnsafePeopleName 

            };

            return View(model);
        }


    }
}