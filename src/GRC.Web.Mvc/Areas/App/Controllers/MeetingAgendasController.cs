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
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_MeetingAgendas)]
    public class MeetingAgendasController : GRCControllerBase
    {
        private readonly IMeetingAgendasAppService _meetingAgendasAppService;
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;

        public MeetingAgendasController(IRepository<MeetingAgendas> meetingAgendaRepository,IMeetingAgendasAppService meetingAgendasAppService)
        {
            _meetingAgendasAppService = meetingAgendasAppService;
            _meetingAgendaRepository = meetingAgendaRepository;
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
            List<MeetingAgendaDto> meetingAgenda = null;
            if (id.HasValue)
            {
                getMeetingAgendaForEditOutput = await _meetingAgendasAppService.GetMeetingAgendaForEdit(new EntityDto { Id = (int)id });
                meetingAgenda = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in _meetingAgendaRepository.GetAll()
                                                                         where o.LTMeetingTypeId == getMeetingAgendaForEditOutput.MeetingAgenda.LTMeetingTypeId
                                                                         select o).ToList();

            }
            else
            {
                getMeetingAgendaForEditOutput = new GetMeetingAgendaForEditOutput
                {
                    MeetingAgenda = new CreateOrEditMeetingAgendaDto()
                };
            }

            var viewModel = new CreateOrEditMeetingAgendaViewModel()
            {
                MeetingAgenda = getMeetingAgendaForEditOutput.MeetingAgenda,
                MeetingAgendaList = meetingAgenda,
                LTMeetingTypeMeetingTypeName = getMeetingAgendaForEditOutput.LTMeetingTypeMeetingTypeName,
                MeetingAgendaLTMeetingTypeList = await _meetingAgendasAppService.GetAllLTMeetingTypeForTableDropdown(),
            };

            return View(viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Create, AppPermissions.Pages_Administration_LTMeetingTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetMeetingAgendaForEditOutput getMeetingAgendaForEditOutput;
            List<MeetingAgendaDto> meetingAgenda = null;
            if (id.HasValue)
            {
                getMeetingAgendaForEditOutput = await _meetingAgendasAppService.GetMeetingAgendaForEdit(new EntityDto { Id = (int)id });
                meetingAgenda = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in _meetingAgendaRepository.GetAll()
                                                                         where o.LTMeetingTypeId == getMeetingAgendaForEditOutput.MeetingAgenda.LTMeetingTypeId
                                                                         select o).ToList();

            }
            else
            {
                getMeetingAgendaForEditOutput = new GetMeetingAgendaForEditOutput
                {
                    MeetingAgenda = new CreateOrEditMeetingAgendaDto()
                };
            }

            var viewModel = new CreateOrEditMeetingAgendaViewModel()
            {
                MeetingAgenda = getMeetingAgendaForEditOutput.MeetingAgenda,
                MeetingAgendaList = meetingAgenda,
                LTMeetingTypeMeetingTypeName = getMeetingAgendaForEditOutput.LTMeetingTypeMeetingTypeName,
                MeetingAgendaLTMeetingTypeList = await _meetingAgendasAppService.GetAllLTMeetingTypeForTableDropdown(),
            };


            return PartialView("_CreateOrEditModal", viewModel);
        }



        //        public async Task<ActionResult> ViewMeetingAgenda(int id)
        //        {
        //			var getMeetingAgendaForViewDto = await _meetingAgendasAppService.GetMeetingAgendaForView(id);

        //            var model = new MeetingAgendaViewModel()
        //            {
        //                MeetingAgenda = getMeetingAgendaForViewDto.MeetingAgenda
        //                , LTMeetingTypeMeetingTypeName = getMeetingAgendaForViewDto.LTMeetingTypeMeetingTypeName 

        //            };

        //            return View(model);
        //        }


    }
}