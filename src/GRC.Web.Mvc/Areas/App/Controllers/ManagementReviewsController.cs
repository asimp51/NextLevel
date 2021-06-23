using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementReviews;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using GRC.Authorization.Users;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using Abp.Authorization;
using System.Globalization;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews)]
    public class ManagementReviewsController : GRCControllerBase
    {
        private readonly IManagementReviewsAppService _managementReviewsAppService;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
        private readonly IRepository<MeetingAttendee> _meetingAttendeeRepository;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;

        public ManagementReviewsController(IRepository<AgendaMinute> agendaMinuteRepository,IRepository<MeetingAttendee> meetingAttendeeRepository,IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<MeetingAgendas> meetingAgendaRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<User, long> userRepository, IManagementReviewsAppService managementReviewsAppService)
        {
            _managementReviewsAppService = managementReviewsAppService;
          
            _userRepository = userRepository;
            _managementReviewParticipantRepository = managementReviewParticipantRepository;
            _meetingAgendaRepository = meetingAgendaRepository;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
            _meetingAttendeeRepository = meetingAttendeeRepository;
            _agendaMinuteRepository = agendaMinuteRepository;
        }


        public ActionResult Index()
        {
            var model = new ManagementReviewsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews_Create, AppPermissions.Pages_ManagementReviews_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetManagementReviewForEditOutput getManagementReviewForEditOutput;
            List<User> Participants = null;
              List<long> MemberedParticipant = null;
            List<long> MemberedAttendee = null;

            List<ManagementReviewAgendaDto> Agenda = null;

            if (id.HasValue){
                getManagementReviewForEditOutput = await _managementReviewsAppService.GetManagementReviewForEdit(new EntityDto { Id = (int)id });
                MemberedAttendee = (from o in _meetingAttendeeRepository.GetAll()
                                       where o.ManagementReviewId == id
                                       select Convert.ToInt64(o.UserId)).ToList();
                MemberedParticipant = (from o in _managementReviewParticipantRepository.GetAll()
                                       where o.ManagementReviewId == id
                                       select Convert.ToInt64(o.ParticipantId)).ToList();
                Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(from o in _managementReviewAgendaRepository.GetAll()
                                                                           where o.ManagementReviewId == id
                                                                           select o).ToList();
            }
				else {
					getManagementReviewForEditOutput = new GetManagementReviewForEditOutput{
						ManagementReview = new CreateOrEditManagementReviewDto()
					};
                //	getManagementReviewForEditOutput.ManagementReview.StartTime = DateTime.Now;
                //	getManagementReviewForEditOutput.ManagementReview.EndTime = DateTime.Now;

            }
            Participants = _userRepository.GetAllList();

            var viewModel = new CreateOrEditManagementReviewViewModel()
				{
					ManagementReview = getManagementReviewForEditOutput.ManagementReview,
					LTMeetingTypeMeetingTypeName = getManagementReviewForEditOutput.LTMeetingTypeMeetingTypeName,
					OrganizationUnitDisplayName = getManagementReviewForEditOutput.OrganizationUnitDisplayName,
					LTMonitoringFrequencyFrequencyName = getManagementReviewForEditOutput.LTMonitoringFrequencyFrequencyName,
					ManagementReviewLTMeetingTypeList = await _managementReviewsAppService.GetAllLTMeetingTypeForTableDropdown(),
					ManagementReviewOrganizationUnitList = await _managementReviewsAppService.GetAllOrganizationUnitForTableDropdown(),
					ManagementReviewLTMonitoringFrequencyList = await _managementReviewsAppService.GetAllLTMonitoringFrequencyForTableDropdown(),
                Participant = Participants,
                Agenda = Agenda,
                MemberedParticipant = MemberedParticipant,
                MemberedAttendee= MemberedAttendee
            };

				return View(viewModel);
			}
        [HttpPost]
        public async Task<PartialViewResult> GetAgenda(int? id)
        {
            var viewModel = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in await _meetingAgendaRepository.GetAllListAsync()
                                                                     where o.LTMeetingTypeId == id
                                                                     select o).ToList();

            return PartialView("_GetAgenda", viewModel);
        }

        public async Task<ActionResult> ViewManagementReview(int id)
        {
			var getManagementReviewForViewDto = await _managementReviewsAppService.GetManagementReviewForView(id);

            var model = new ManagementReviewViewModel()
            {
                ManagementReview = getManagementReviewForViewDto.ManagementReview
                , LTMeetingTypeMeetingTypeName = getManagementReviewForViewDto.LTMeetingTypeMeetingTypeName 

                , OrganizationUnitDisplayName = getManagementReviewForViewDto.OrganizationUnitDisplayName 

                , LTMonitoringFrequencyFrequencyName = getManagementReviewForViewDto.LTMonitoringFrequencyFrequencyName 

            };

            return View(model);
        }

        public async Task<PartialViewResult> MeetingMinutes(int id)
        {
            //var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            //var model = new AgendaTaskViewModel()
            //{
            //    AgendaTask = getAgendaTaskForViewDto.AgendaTask
            //    ,
            //    UserName = getAgendaTaskForViewDto.UserName

            //};

            return PartialView("MinutesOfMeeting");
        }

        public async Task<PartialViewResult> GetReport(CreateOrEditManagementReviewDto obj)
        {
            obj.StartTime = DateTime.ParseExact(obj.StartTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            obj.EndTime = DateTime.ParseExact(obj.EndTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            obj.ParticipantsName = string.Join(", ", obj.ParticipantName);
            return PartialView("_Report", obj);
        }

        [HttpPost]
        [AbpAllowAnonymous]
        public async Task<ActionResult> GetPercentage(int? id)
        {
            var viewModel = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in await _managementReviewAgendaRepository.GetAllListAsync()
                                                                     where o.ManagementReviewId == id
                                                                     select o).ToList();
            var meetingAgendaCount = viewModel.Count();
            int TotalMin = 0;
            decimal percentage;
            foreach(var itm in viewModel)
            {
               int data= (from o in await _agendaMinuteRepository.GetAllListAsync()
                 where o.AgendaId == itm.Id
                 select o).Count();
                TotalMin = TotalMin + data;
            }
            percentage = (TotalMin / meetingAgendaCount) * 100;
            return Json(percentage);
        }
    }
}