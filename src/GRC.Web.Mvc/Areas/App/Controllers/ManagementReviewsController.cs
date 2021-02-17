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
using Abp.Organizations;
using System.Collections.Generic;
using GRC.Dto;
using GRC.LookUps.Dtos;
using Abp.Domain.Repositories;
using GRC.LookUps;
using GRC.Authorization.Users;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Web.Areas.App.Models.MeetingAgendas;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews)]
    public class ManagementReviewsController : GRCControllerBase
    {
        private readonly IManagementReviewsAppService _managementReviewsAppService;
        private readonly IRepository<OrganizationUnit,long> _organizationUnitRepository;
        private readonly IRepository<LTMeetingType> _lookup_ltMeetingTypeRepository;
        private readonly IRepository<LTMonitoringFrequency> _ltMonitoringFrequencyRepository;
        private readonly IRepository<User,long> _userRepository;
        private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;

        public ManagementReviewsController(IRepository<LTMonitoringFrequency> ltMonitoringFrequencyRepository,IRepository<ManagementReviewAgenda> managementReviewAgendaRepository,IRepository<MeetingAgendas> meetingAgendaRepository,IRepository<ManagementReviewParticipant> managementReviewParticipantRepository,IRepository<User, long> userRepository, IRepository<LTMeetingType> lookup_ltMeetingTypeRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IManagementReviewsAppService managementReviewsAppService)
        {
            _managementReviewsAppService = managementReviewsAppService;
            _organizationUnitRepository = organizationUnitRepository;
            _lookup_ltMeetingTypeRepository = lookup_ltMeetingTypeRepository;
            _userRepository = userRepository;
            _managementReviewParticipantRepository = managementReviewParticipantRepository;
            _meetingAgendaRepository = meetingAgendaRepository;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
            _ltMonitoringFrequencyRepository = ltMonitoringFrequencyRepository;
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
            List<OrganizationUnitDto> OrganizationUnits = null;
            List<LTMeetingTypeDto> MeetingType = null;
            List<User> Participants = null;
            List<ManagementReviewAgendaDto> Agenda = null;
            List<LTMonitoringFrequencyDto> MonitoringFrequency = null;

            List<long> MemberedParticipant = null;
            if (id.HasValue){
					getManagementReviewForEditOutput = await _managementReviewsAppService.GetManagementReviewForEdit(new EntityDto { Id = (int) id });
                MemberedParticipant = (from o in _managementReviewParticipantRepository.GetAll()
                                         where o.ManagementReviewId== id
                                       select Convert.ToInt64(o.ParticipantId)).ToList();
                Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(from o in _managementReviewAgendaRepository.GetAll()
                          where o.ManagementReviewId == id
                          select o).ToList();

            }
				else {
					getManagementReviewForEditOutput = new GetManagementReviewForEditOutput{
						ManagementReview = new CreateOrEditManagementReviewDto()
					};
				getManagementReviewForEditOutput.ManagementReview.MeetingDate = DateTime.Now;
				}
            Participants = _userRepository.GetAllList();
            OrganizationUnits = ObjectMapper.Map<List<OrganizationUnitDto>>(_organizationUnitRepository.GetAllList());
            MeetingType = ObjectMapper.Map<List<LTMeetingTypeDto>>(_lookup_ltMeetingTypeRepository.GetAllList());
            MonitoringFrequency = ObjectMapper.Map<List<LTMonitoringFrequencyDto>>(_ltMonitoringFrequencyRepository.GetAll());
            var viewModel = new CreateOrEditManagementReviewViewModel()
				{
					ManagementReview = getManagementReviewForEditOutput.ManagementReview,  
                    Department= OrganizationUnits,
                    MeetingType= MeetingType,
                    Participant= Participants,
                    Agenda=Agenda,
                    MemberedParticipant=MemberedParticipant,
                    MonitoringFrequency= MonitoringFrequency
            };

				return View(viewModel);
			}



        [HttpPost]
        public async Task<PartialViewResult> GetAgenda(int? id)
        {
            var viewModel = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in  await _meetingAgendaRepository.GetAllListAsync()
                             where o.LTMeetingTypeId == id
                             select o).ToList();

            return PartialView("_GetAgenda", viewModel);
        }


   //     public async Task<ActionResult> ViewManagementReview(int id)
   //     {
			//var getManagementReviewForViewDto = await _managementReviewsAppService.GetManagementReviewForView(id);

   //         var model = new ManagementReviewViewModel()
   //         {
   //             ManagementReview = getManagementReviewForViewDto.ManagementReview
   //         };

   //         return View(model);
   //     }


    }
}