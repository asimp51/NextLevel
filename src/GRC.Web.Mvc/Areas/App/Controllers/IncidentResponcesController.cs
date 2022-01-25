using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentResponces;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentResponces)]
    public class IncidentResponcesController : GRCControllerBase
    {
        private readonly IIncidentResponcesAppService _incidentResponcesAppService;

        public IncidentResponcesController(IIncidentResponcesAppService incidentResponcesAppService)
        {
            _incidentResponcesAppService = incidentResponcesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentResponcesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_IncidentResponces_Create, AppPermissions.Pages_IncidentResponces_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentResponceForEditOutput getIncidentResponceForEditOutput;

				if (id.HasValue){
					getIncidentResponceForEditOutput = await _incidentResponcesAppService.GetIncidentResponceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentResponceForEditOutput = new GetIncidentResponceForEditOutput{
						IncidentResponce = new CreateOrEditIncidentResponceDto()
					};
				getIncidentResponceForEditOutput.IncidentResponce.NotifiedDate = DateTime.Now;
				getIncidentResponceForEditOutput.IncidentResponce.TargetDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditIncidentResponceViewModel()
				{
					IncidentResponce = getIncidentResponceForEditOutput.IncidentResponce,
					UserName = getIncidentResponceForEditOutput.UserName,
					IncidentResponceUserList = await _incidentResponcesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncidentResponce(int id)
        {
			var getIncidentResponceForViewDto = await _incidentResponcesAppService.GetIncidentResponceForView(id);

            var model = new IncidentResponceViewModel()
            {
                IncidentResponce = getIncidentResponceForViewDto.IncidentResponce
                , UserName = getIncidentResponceForViewDto.UserName 

            };

            return View(model);
        }


    }
}