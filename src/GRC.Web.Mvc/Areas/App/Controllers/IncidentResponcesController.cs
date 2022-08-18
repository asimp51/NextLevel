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
			public async Task<PartialViewResult> CreateOrEditModal(int? incidentid)
			{
				GetIncidentResponceForEditOutput getIncidentResponceForEditOutput;

				
					getIncidentResponceForEditOutput = await _incidentResponcesAppService.GetIncidentResponceForEdit(new EntityDto { Id = (int)incidentid });

			if (getIncidentResponceForEditOutput.IncidentResponce==null) {
				getIncidentResponceForEditOutput = new GetIncidentResponceForEditOutput
				{
					IncidentResponce = new CreateOrEditIncidentResponceDto()
				};
				getIncidentResponceForEditOutput.IncidentResponce.NotifiedDate = DateTime.Now;
				getIncidentResponceForEditOutput.IncidentResponce.TargetDate = DateTime.Now;
			}
				

				var viewModel = new CreateOrEditIncidentResponceModalViewModel()
				{
					IncidentResponce = getIncidentResponceForEditOutput.IncidentResponce,
					UserName = getIncidentResponceForEditOutput.UserName,
					IncidentIncidentCode = getIncidentResponceForEditOutput.IncidentIncidentCode,
					IncidentResponceUserList = await _incidentResponcesAppService.GetAllUserForTableDropdown(),
					IncidentResponceIncidentList = await _incidentResponcesAppService.GetAllIncidentForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentResponceModal(int id)
        {
			var getIncidentResponceForViewDto = await _incidentResponcesAppService.GetIncidentResponceForView(id);

            var model = new IncidentResponceViewModel()
            {
                IncidentResponce = getIncidentResponceForViewDto.IncidentResponce
                , UserName = getIncidentResponceForViewDto.UserName 

                , IncidentIncidentCode = getIncidentResponceForViewDto.IncidentIncidentCode 

            };

            return PartialView("_ViewIncidentResponceModal", model);
        }


    }
}