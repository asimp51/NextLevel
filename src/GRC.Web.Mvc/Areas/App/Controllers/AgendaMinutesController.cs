using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AgendaMinutes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AgendaMinutes)]
    public class AgendaMinutesController : GRCControllerBase
    {
        private readonly IAgendaMinutesAppService _agendaMinutesAppService;

        public AgendaMinutesController(IAgendaMinutesAppService agendaMinutesAppService)
        {
            _agendaMinutesAppService = agendaMinutesAppService;
        }

        public ActionResult Index()
        {
            var model = new AgendaMinutesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_AgendaMinutes_Create, AppPermissions.Pages_AgendaMinutes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAgendaMinuteForEditOutput getAgendaMinuteForEditOutput;

				if (id.HasValue){
					getAgendaMinuteForEditOutput = await _agendaMinutesAppService.GetAgendaMinuteForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAgendaMinuteForEditOutput = new GetAgendaMinuteForEditOutput{
						AgendaMinute = new CreateOrEditAgendaMinuteDto()
					};
				}

				var viewModel = new CreateOrEditAgendaMinuteViewModel()
				{
					AgendaMinute = getAgendaMinuteForEditOutput.AgendaMinute,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewAgendaMinute(int id)
        {
			var getAgendaMinuteForViewDto = await _agendaMinutesAppService.GetAgendaMinuteForView(id);

            var model = new AgendaMinuteViewModel()
            {
                AgendaMinute = getAgendaMinuteForViewDto.AgendaMinute
            };

            return View(model);
        }


    }
}