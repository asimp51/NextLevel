using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentFiles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentFiles)]
    public class IncidentFilesController : GRCControllerBase
    {
        private readonly IIncidentFilesAppService _incidentFilesAppService;

        public IncidentFilesController(IIncidentFilesAppService incidentFilesAppService)
        {
            _incidentFilesAppService = incidentFilesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentFilesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentFiles_Create, AppPermissions.Pages_IncidentFiles_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentFileForEditOutput getIncidentFileForEditOutput;

				if (id.HasValue){
					getIncidentFileForEditOutput = await _incidentFilesAppService.GetIncidentFileForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentFileForEditOutput = new GetIncidentFileForEditOutput{
						IncidentFile = new CreateOrEditIncidentFileDto()
					};
				}

				var viewModel = new CreateOrEditIncidentFileViewModel()
				{
					IncidentFile = getIncidentFileForEditOutput.IncidentFile,
					IncidentIncidentName = getIncidentFileForEditOutput.IncidentIncidentName,
					IncidentFileIncidentList = await _incidentFilesAppService.GetAllIncidentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentFile(int id)
        {
			var getIncidentFileForViewDto = await _incidentFilesAppService.GetIncidentFileForView(id);

            var model = new IncidentFileViewModel()
            {
                IncidentFile = getIncidentFileForViewDto.IncidentFile
                , IncidentIncidentName = getIncidentFileForViewDto.IncidentIncidentName 

            };

            return View(model);
        }


    }
}