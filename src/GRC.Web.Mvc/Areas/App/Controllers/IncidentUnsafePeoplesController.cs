using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentUnsafePeoples;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafePeoples)]
    public class IncidentUnsafePeoplesController : GRCControllerBase
    {
        private readonly IIncidentUnsafePeoplesAppService _incidentUnsafePeoplesAppService;

        public IncidentUnsafePeoplesController(IIncidentUnsafePeoplesAppService incidentUnsafePeoplesAppService)
        {
            _incidentUnsafePeoplesAppService = incidentUnsafePeoplesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentUnsafePeoplesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentUnsafePeoples_Create, AppPermissions.Pages_IncidentUnsafePeoples_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentUnsafePeopleForEditOutput getIncidentUnsafePeopleForEditOutput;

				if (id.HasValue){
					getIncidentUnsafePeopleForEditOutput = await _incidentUnsafePeoplesAppService.GetIncidentUnsafePeopleForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentUnsafePeopleForEditOutput = new GetIncidentUnsafePeopleForEditOutput{
						IncidentUnsafePeople = new CreateOrEditIncidentUnsafePeopleDto()
					};
				}

				var viewModel = new CreateOrEditIncidentUnsafePeopleModalViewModel()
				{
					IncidentUnsafePeople = getIncidentUnsafePeopleForEditOutput.IncidentUnsafePeople,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentUnsafePeopleModal(int id)
        {
			var getIncidentUnsafePeopleForViewDto = await _incidentUnsafePeoplesAppService.GetIncidentUnsafePeopleForView(id);

            var model = new IncidentUnsafePeopleViewModel()
            {
                IncidentUnsafePeople = getIncidentUnsafePeopleForViewDto.IncidentUnsafePeople
            };

            return PartialView("_ViewIncidentUnsafePeopleModal", model);
        }


    }
}