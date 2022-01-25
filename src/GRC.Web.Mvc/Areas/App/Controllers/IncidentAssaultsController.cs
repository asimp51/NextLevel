using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentAssaults;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentAssaults)]
    public class IncidentAssaultsController : GRCControllerBase
    {
        private readonly IIncidentAssaultsAppService _incidentAssaultsAppService;

        public IncidentAssaultsController(IIncidentAssaultsAppService incidentAssaultsAppService)
        {
            _incidentAssaultsAppService = incidentAssaultsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentAssaultsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentAssaults_Create, AppPermissions.Pages_IncidentAssaults_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentAssaultForEditOutput getIncidentAssaultForEditOutput;

				if (id.HasValue){
					getIncidentAssaultForEditOutput = await _incidentAssaultsAppService.GetIncidentAssaultForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentAssaultForEditOutput = new GetIncidentAssaultForEditOutput{
						IncidentAssault = new CreateOrEditIncidentAssaultDto()
					};
				}

				var viewModel = new CreateOrEditIncidentAssaultViewModel()
				{
					IncidentAssault = getIncidentAssaultForEditOutput.IncidentAssault,
					UserName = getIncidentAssaultForEditOutput.UserName,
					OrganizationUnitDisplayName = getIncidentAssaultForEditOutput.OrganizationUnitDisplayName,
					IncidentIncidentName = getIncidentAssaultForEditOutput.IncidentIncidentName,
					IncidentAssaultUserList = await _incidentAssaultsAppService.GetAllUserForTableDropdown(),
					IncidentAssaultOrganizationUnitList = await _incidentAssaultsAppService.GetAllOrganizationUnitForTableDropdown(),
					IncidentAssaultIncidentList = await _incidentAssaultsAppService.GetAllIncidentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentAssault(int id)
        {
			var getIncidentAssaultForViewDto = await _incidentAssaultsAppService.GetIncidentAssaultForView(id);

            var model = new IncidentAssaultViewModel()
            {
                IncidentAssault = getIncidentAssaultForViewDto.IncidentAssault
                , UserName = getIncidentAssaultForViewDto.UserName 

                , OrganizationUnitDisplayName = getIncidentAssaultForViewDto.OrganizationUnitDisplayName 

                , IncidentIncidentName = getIncidentAssaultForViewDto.IncidentIncidentName 

            };

            return View(model);
        }


    }
}