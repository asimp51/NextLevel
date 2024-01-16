using Abp.Domain.Repositories;
using Abp.Organizations;
using DevExpress.DataAccess.ObjectBinding;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Users;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Sessions.Dto;
using Abp.ObjectMapping;
using AutoMapper;
using GRC.Web.Controllers;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Meeting")]
    [HighlightedClass]
    public class MeetingDataSource : GRCControllerBase
    {
        private readonly IRepository<ManagementReview> _managementReviewRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
        private readonly IRepository<MeetingAttendee> _meetingAttendeeRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
        private readonly IRepository<LTMeetingType> _ltMeetingTypeRepository;

        
        public MeetingDataSource(IRepository<LTMeetingType> ltMeetingTypeRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<ManagementReview> managementReviewRepository, IRepository<AgendaMinute> agendaMinuteRepository, IRepository<MeetingAttendee> meetingAttendeeRepository, IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<MeetingAgendas> meetingAgendaRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<User, long> userRepository, IManagementReviewsAppService managementReviewsAppService)
        {
            _userRepository = userRepository;
            _managementReviewParticipantRepository = managementReviewParticipantRepository;
            _meetingAgendaRepository = meetingAgendaRepository;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
            _meetingAttendeeRepository = meetingAttendeeRepository;
            _managementReviewRepository = managementReviewRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _agendaMinuteRepository = agendaMinuteRepository;
            _ltMeetingTypeRepository = ltMeetingTypeRepository;

        }

        public MeetingDataSource()
        {
            // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
             throw new NotSupportedException();
           // Items = GetMinutes();

        }
        public MeetingDataSource(int Id)
        {
            Items = GetMinutes();

        }

        public IList<GetManagementReviewForViewDto>GetMinutes()
        {


            var viewModel = (from o in _managementReviewRepository.GetAll()
                             let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                          where a.ManagementReviewId == o.Id
                                          select a
                             let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                               join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id
                                               where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                               select o2
                             let Minutes = from a in _managementReviewAgendaRepository.GetAll()
                                           join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
                                           where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
                                           select m
                                           //let Task = from a in _agendaMinuteRepository.GetAll()
                                           //           join m in _agendaTaskRepository.GetAll() on a.Id equals m.MasterRecordId
                                           //           where m.ModuleId == 1
                                           //           select m

                             where o.Id == 1
                             select new GetManagementReviewForViewDto()
                             {
                                 ManagementReview = new ManagementReviewDto
                                 {
                                     Objective = o.Objective,
                                     StartTime = o.StartTime,
                                     EndTime = o.EndTime,
                                     MeetingLocation = o.MeetingLocation,
                                     MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                     OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                 },
                                 Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                 Participant = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
                                 Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
                                 //Task= ObjectMapper.Map<List<AgendaTaskDto>>(Task)

                             }).ToList();



            return viewModel.ToList();
        }

        public IList<GetManagementReviewForViewDto> Items { get; set; }

    }
}
