using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.MeetingAgendas;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_MeetingAgendas)]
    public class MeetingAgendasController : GRCControllerBase
    {
        private readonly IMeetingAgendasAppService _meetingAgendasAppService;

        public MeetingAgendasController(IMeetingAgendasAppService meetingAgendasAppService)
        {
            _meetingAgendasAppService = meetingAgendasAppService;
        }

        public ActionResult Index()
        {
            var model = new MeetingAgendasViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_MeetingAgendas_Create, AppPermissions.Pages_MeetingAgendas_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetMeetingAgendaForEditOutput getMeetingAgendaForEditOutput;

				if (id.HasValue){
					getMeetingAgendaForEditOutput = await _meetingAgendasAppService.GetMeetingAgendaForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getMeetingAgendaForEditOutput = new GetMeetingAgendaForEditOutput{
						MeetingAgenda = new CreateOrEditMeetingAgendaDto()
					};
				}

				var viewModel = new CreateOrEditMeetingAgendaViewModel()
				{
					MeetingAgenda = getMeetingAgendaForEditOutput.MeetingAgenda,
					LTMeetingTypeMeetingTypeName = getMeetingAgendaForEditOutput.LTMeetingTypeMeetingTypeName,
					MeetingAgendaLTMeetingTypeList = await _meetingAgendasAppService.GetAllLTMeetingTypeForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewMeetingAgenda(int id)
        {
			var getMeetingAgendaForViewDto = await _meetingAgendasAppService.GetMeetingAgendaForView(id);

            var model = new MeetingAgendaViewModel()
            {
                MeetingAgenda = getMeetingAgendaForViewDto.MeetingAgenda
                , LTMeetingTypeMeetingTypeName = getMeetingAgendaForViewDto.LTMeetingTypeMeetingTypeName 

            };

            return View(model);
        }


    }
}