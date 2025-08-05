using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Organizations;
using Abp.Runtime.Session;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.HSE;
using GRC.LookUps;
using GRC.MRM.Dtos;
using GRC.MRM.Exporting;
using GRC.MultiTenancy;
using GRC.Notifications;
using GRC.Sessions.Dto;
using GRC.StoreProcedure;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using MimeKit;
using Newtonsoft.Json;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace GRC.MRM
{
	[AbpAuthorize(AppPermissions.Pages_ManagementReviews)]
	public class ManagementReviewsAppService : GRCAppServiceBase, IManagementReviewsAppService
	{
		private readonly IRepository<ManagementReview> _managementReviewRepository;
		private readonly IRepository<LTMeetingType, int> _lookup_ltMeetingTypeRepository;
		private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
		private readonly IRepository<LTMonitoringFrequency, int> _lookup_ltMonitoringFrequencyRepository;
		private readonly IManagementReviewsExcelExporter _managementReviewsExcelExporter;
		private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
		private readonly IRepository<AgendaTask> _agendaTaskRepository;
		private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
		private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
		private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
		private readonly IEmailSender _emailSender;
		private readonly TenantManager _tenantManager;
		private readonly IHostEnvironment _env;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<MeetingAttendee> _meetingAttendeeRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ManagementReviewsAppService(IHttpContextAccessor httpContextAccessor,IRepository<Todolist> todolistRepository,IBackgroundJobManager backgroundJobManager,IRepository<MeetingAttendee> meetingAttendeeRepository,IUnitOfWorkManager unitOfWorkManager, IRepository<User, long> lookup_userRepository,IStoreProcedureRepository storeProcedureRepository,IHostEnvironment env,TenantManager tenantManager,IEmailSender emailSender,UserManager userManager,IAppNotifier appNotifier,IUserEmailer userEmailer,IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<AgendaMinute> agendaMinuteRepository, IRepository<ManagementReview> managementReviewRepository, IManagementReviewsExcelExporter managementReviewsExcelExporter, IRepository<LTMeetingType, int> lookup_ltMeetingTypeRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<LTMonitoringFrequency, int> lookup_ltMonitoringFrequencyRepository)
		{
            _httpContextAccessor = httpContextAccessor;
            _managementReviewRepository = managementReviewRepository;
			_lookup_ltMeetingTypeRepository = lookup_ltMeetingTypeRepository;
			_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_lookup_ltMonitoringFrequencyRepository = lookup_ltMonitoringFrequencyRepository;
			_managementReviewRepository = managementReviewRepository;
			_managementReviewsExcelExporter = managementReviewsExcelExporter;
			_agendaMinuteRepository = agendaMinuteRepository;
			_agendaTaskRepository = agendaTaskRepository;
			_managementReviewAgendaRepository = managementReviewAgendaRepository;
			_managementReviewParticipantRepository = managementReviewParticipantRepository;
			_managementSystemTypeRepository = managementSystemTypeRepository;
			_organizationUnitRepository = organizationUnitRepository;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_emailSender = emailSender;
			_env = env;
			_lookup_userRepository = lookup_userRepository;
            _tenantManager = tenantManager;
			_storeProcedureRepository = storeProcedureRepository;
            _unitOfWorkManager = unitOfWorkManager;
			_meetingAttendeeRepository = meetingAttendeeRepository;
			            BackgroundJobManager = backgroundJobManager;
			_todolistRepository = todolistRepository;
        }

        public async Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input)
		{
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredManagementReviews = _managementReviewRepository.GetAll();
                //.Include(e => e.MeetingTypeFk)
                //.Include(e => e.OrganizationUnitFk)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.MeetingLocation.Contains(input.Filter))
                //.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
                //.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingLocationFilter), e => e.MeetingLocation == input.MeetingLocationFilter)
                //.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
                //.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
                //.WhereIf(input.IsNotifyFilter > -1, e => (input.IsNotifyFilter == 1 && e.IsNotify) || (input.IsNotifyFilter == 0 && !e.IsNotify))
                //.WhereIf(input.IsCompletedFilter > -1, e => (input.IsCompletedFilter == 1 && e.IsCompleted) || (input.IsCompletedFilter == 0 && !e.IsCompleted))
                //.WhereIf(input.MinNotificationDateFilter != null, e => e.NotificationDate >= input.MinNotificationDateFilter)
                //.WhereIf(input.MaxNotificationDateFilter != null, e => e.NotificationDate <= input.MaxNotificationDateFilter)
                //.WhereIf(input.MinCompletedDateFilter != null, e => e.CompletedDate >= input.MinCompletedDateFilter)
                //.WhereIf(input.MaxCompletedDateFilter != null, e => e.CompletedDate <= input.MaxCompletedDateFilter)
                //.WhereIf(input.IsCommunicatedFilter > -1, e => (input.IsCommunicatedFilter == 1 && e.IsCommunicated) || (input.IsCommunicatedFilter == 0 && !e.IsCommunicated))
                //.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
                //.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
                //.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                //.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                //.WhereIf(input.MinReminderTimeFilter != null, e => e.ReminderTime >= input.MinReminderTimeFilter)
                //.WhereIf(input.MaxReminderTimeFilter != null, e => e.ReminderTime <= input.MaxReminderTimeFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.LTMeetingTypeMeetingTypeNameFilter), e => e.MeetingTypeFk != null && e.MeetingTypeFk.MeetingTypeName == input.LTMeetingTypeMeetingTypeNameFilter)
                //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                var pagedAndFilteredManagementReviews = filteredManagementReviews
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var managementReviews = from o in pagedAndFilteredManagementReviews
                                        join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.MeetingTypeId equals o1.Id into j1
                                        from s1 in j1.DefaultIfEmpty()

                                        join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                                        from s2 in j2.DefaultIfEmpty()

                                        join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                                        from s3 in j3.DefaultIfEmpty()

                                        select new GetManagementReviewForViewDto()
                                        {
                                            ManagementReview = new ManagementReviewDto
                                            {

                                                AutoCode = o.AutoCode,
                                                Objective = o.Objective,
                                                StartTime = o.StartTime,
                                                MeetingLocation = o.MeetingLocation,
                                                EndTime = o.EndTime,
                                                IsNotify = o.IsNotify,
                                                IsCompleted = o.IsCompleted,
                                                NotificationDate = o.NotificationDate,
                                                CompletedDate = o.CompletedDate,
                                                IsCommunicated = o.IsCommunicated,
                                                Progress = o.Progress,
                                                Status = o.Status.Value,
                                                ReminderTime = o.ReminderTime,
                                                Id = o.Id,
                                                Duration = o.Duration,
                                                CreationTime = o.CreationTime,
                                                CreatorUserId = o.CreatorUserId,

                                            },
                                            UserName = s3 == null || s3.FullName == null ? "" : s3.FullName.ToString(),

                                            LTMeetingTypeMeetingTypeName = s1 == null || s1.MeetingTypeName == null ? "" : s1.MeetingTypeName.ToString(),
                                            OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                            //LTMonitoringFrequencyFrequencyName = s3 == null || s3.FrequencyName == null ? "" : s3.FrequencyName.ToString()
                                        };

                var totalCount = await filteredManagementReviews.CountAsync();

                return new PagedResultDto<GetManagementReviewForViewDto>(
                    totalCount,
                    await managementReviews.ToListAsync()
                );

            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
                //using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //{
                var filteredManagementReviews = _managementReviewRepository.GetAll().Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId));
                    //.Include(e => e.MeetingTypeFk)
                    //.Include(e => e.OrganizationUnitFk)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.MeetingLocation.Contains(input.Filter))
                    //.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
                    //.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingLocationFilter), e => e.MeetingLocation == input.MeetingLocationFilter)
                    //.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
                    //.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
                    //.WhereIf(input.IsNotifyFilter > -1, e => (input.IsNotifyFilter == 1 && e.IsNotify) || (input.IsNotifyFilter == 0 && !e.IsNotify))
                    //.WhereIf(input.IsCompletedFilter > -1, e => (input.IsCompletedFilter == 1 && e.IsCompleted) || (input.IsCompletedFilter == 0 && !e.IsCompleted))
                    //.WhereIf(input.MinNotificationDateFilter != null, e => e.NotificationDate >= input.MinNotificationDateFilter)
                    //.WhereIf(input.MaxNotificationDateFilter != null, e => e.NotificationDate <= input.MaxNotificationDateFilter)
                    //.WhereIf(input.MinCompletedDateFilter != null, e => e.CompletedDate >= input.MinCompletedDateFilter)
                    //.WhereIf(input.MaxCompletedDateFilter != null, e => e.CompletedDate <= input.MaxCompletedDateFilter)
                    //.WhereIf(input.IsCommunicatedFilter > -1, e => (input.IsCommunicatedFilter == 1 && e.IsCommunicated) || (input.IsCommunicatedFilter == 0 && !e.IsCommunicated))
                    //.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
                    //.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
                    //.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                    //.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                    //.WhereIf(input.MinReminderTimeFilter != null, e => e.ReminderTime >= input.MinReminderTimeFilter)
                    //.WhereIf(input.MaxReminderTimeFilter != null, e => e.ReminderTime <= input.MaxReminderTimeFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.LTMeetingTypeMeetingTypeNameFilter), e => e.MeetingTypeFk != null && e.MeetingTypeFk.MeetingTypeName == input.LTMeetingTypeMeetingTypeNameFilter)
                    //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                    var pagedAndFilteredManagementReviews = filteredManagementReviews
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                    var managementReviews = from o in pagedAndFilteredManagementReviews
                                            join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.MeetingTypeId equals o1.Id into j1
                                            from s1 in j1.DefaultIfEmpty()

                                            join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                                            from s2 in j2.DefaultIfEmpty()

                                            join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                                            from s3 in j3.DefaultIfEmpty()

                                            select new GetManagementReviewForViewDto()
                                            {
                                                ManagementReview = new ManagementReviewDto
                                                {

                                                    AutoCode = o.AutoCode,
                                                    Objective = o.Objective,
                                                    StartTime = o.StartTime,
                                                    MeetingLocation = o.MeetingLocation,
                                                    EndTime = o.EndTime,
                                                    IsNotify = o.IsNotify,
                                                    IsCompleted = o.IsCompleted,
                                                    NotificationDate = o.NotificationDate,
                                                    CompletedDate = o.CompletedDate,
                                                    IsCommunicated = o.IsCommunicated,
                                                    Progress = o.Progress,
                                                    Status = o.Status.Value,
                                                    ReminderTime = o.ReminderTime,
                                                    Id = o.Id,
                                                    Duration=o.Duration,
                                                    CreationTime = o.CreationTime,
                                                    CreatorUserId = o.CreatorUserId,

                                                },
                                                UserName = s3 == null || s3.FullName == null ? "" : s3.FullName.ToString(),

                                                LTMeetingTypeMeetingTypeName = s1 == null || s1.MeetingTypeName == null ? "" : s1.MeetingTypeName.ToString(),
                                                OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                                //LTMonitoringFrequencyFrequencyName = s3 == null || s3.FrequencyName == null ? "" : s3.FrequencyName.ToString()
                                            };

                    var totalCount = await filteredManagementReviews.CountAsync();

                    return new PagedResultDto<GetManagementReviewForViewDto>(
                        totalCount,
                        await managementReviews.ToListAsync()
                    );
              //  }


            }
           
		}

		public async Task<GetManagementReviewForViewDto> GetManagementReviewForView(int id)
		{
			var managementReview = await _managementReviewRepository.GetAsync(id);

			var output = new GetManagementReviewForViewDto { ManagementReview = ObjectMapper.Map<ManagementReviewDto>(managementReview) };

			if (output.ManagementReview.MeetingTypeId != null)
			{
				var _lookupLTMeetingType = await _lookup_ltMeetingTypeRepository.FirstOrDefaultAsync((int)output.ManagementReview.MeetingTypeId);
				output.LTMeetingTypeMeetingTypeName = _lookupLTMeetingType?.MeetingTypeName?.ToString();
			}

			if (output.ManagementReview.OrganizationUnitId != null)
			{
				var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementReview.OrganizationUnitId);
				output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
			}

			//if (output.ManagementReview.MonitoringFrequencyId != null)
			//{
			//	var _lookupLTMonitoringFrequency = await _lookup_ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)output.ManagementReview.MonitoringFrequencyId);
			//	output.LTMonitoringFrequencyFrequencyName = _lookupLTMonitoringFrequency?.FrequencyName?.ToString();
			//}

			return output;
		}

		[AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		public async Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input)
		{
          
                var managementReview = await _managementReviewRepository.FirstOrDefaultAsync(input.Id);

                var output = new GetManagementReviewForEditOutput { ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(managementReview) };

                if (output.ManagementReview.MeetingTypeId != null)
                {
                    var _lookupLTMeetingType = await _lookup_ltMeetingTypeRepository.FirstOrDefaultAsync((int)output.ManagementReview.MeetingTypeId);
                    output.LTMeetingTypeMeetingTypeName = _lookupLTMeetingType?.MeetingTypeName?.ToString();
                }

                if (output.ManagementReview.OrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementReview.OrganizationUnitId);
                    output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
                }

            //if (output.ManagementReview.MonitoringFrequencyId != null)
            //{
            //	var _lookupLTMonitoringFrequency = await _lookup_ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)output.ManagementReview.MonitoringFrequencyId);
            //	output.LTMonitoringFrequencyFrequencyName = _lookupLTMonitoringFrequency?.FrequencyName?.ToString();
            //}

            var participants = await _managementReviewParticipantRepository.GetAllListAsync(c=>c.ManagementReviewId==input.Id);
			if(participants.Count == 0)
			{
                var attendees = await _meetingAttendeeRepository.GetAllListAsync(c => c.ManagementReviewId == input.Id);
				 
				foreach(var attendee in attendees)
				{

                    var ManagementReviewParticipant = new ManagementReviewParticipant();
                    if (AbpSession.TenantId != null)
                    {
                        ManagementReviewParticipant.TenantId = (int?)AbpSession.TenantId;
                    }
                    ManagementReviewParticipant.ManagementReviewId = (int)input.Id;
                    ManagementReviewParticipant.ParticipantId = Convert.ToInt32(attendee.UserId);
                    await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);

                }
            }

            return output;
            
           
		}


        public async Task<List<GetManagementReview>> GetMinutes()
        {


            var viewModel = (from o in _managementReviewRepository.GetAll()

                             join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.MeetingTypeId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                             from s2 in j2.DefaultIfEmpty()

                             join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                             from s3 in j3.DefaultIfEmpty()


                             let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                          where a.ManagementReviewId == o.Id
                                          select a
                             let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                               join o2 in _lookup_userRepository.GetAll() on o1.ParticipantId equals o2.Id
                                               where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                               select o2
                             let Minutes = from a in _managementReviewAgendaRepository.GetAll()
                                           join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
                                           where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
                                           select m
                             let Task = from a in _agendaMinuteRepository.GetAll()
                                        join m in _todolistRepository.GetAll() on a.Id equals m.MasterRecordId
                                        where m.ModuleId == 1 && m.MasterRecordId == a.Id && o.ManagementReviewAgendas.Any(c => c.Id == a.AgendaId)
                                        select m

                             select new GetManagementReview()
                             {
                                 ManagementReview = new ManagementReviewDto
                                 {
                                     Objective = o.Objective,
                                     StartTime = o.StartTime,
                                     EndTime = o.EndTime,
                                     MeetingLocation = o.MeetingLocation,
                                     MeetingType = s1.MeetingTypeName ,
                                     OrganizationUnit = s2.DisplayName,
                                 },
                                 Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                 Participants = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
                                 Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
                                 Task = ObjectMapper.Map<List<TodolistDto>>(Task.Include(c => c.AssignedToFk))

                             }).ToList();
            return viewModel;

        }

        public async Task<GetManagementReviewAgendaForViewDto> GetChartDataWithDepatment(int id)
		{
         
                var managementReviewAgenda = await _managementReviewAgendaRepository.GetAsync(id);

                var output = new GetManagementReviewAgendaForViewDto { ManagementReviewAgenda = ObjectMapper.Map<ManagementReviewAgendaDto>(managementReviewAgenda) };

                return output;
            
           
		}

		//public async Task<object> GetChartDataWithStatus(EntityDto input)
		//{
			
		//		var results = (from mr in _managementReviewRepository.GetAll()
		//					   where mr.IsCompleted ==true
		//					   group mr by mr.CreationTime.Month into bGroup
		//					   orderby bGroup.Key
		//					   select new
		//					   {
		//						   Count = bGroup.Count(),
		//						   Month = bGroup.Key
		//					   }
		//						  ).ToList();
		//		var chartData = new ChartDataStructure();
		//		var labels = new List<KeyValuePair<int, string>> {
		//			new KeyValuePair<int,string>(1,"January"),
		//			new KeyValuePair<int,string>(2,"February"),
		//			new KeyValuePair<int,string>(3,"March"),
		//			new KeyValuePair<int,string>(4,"April"),
		//			new KeyValuePair<int,string>(5,"May"),
		//			new KeyValuePair<int,string>(6,"June"),
		//			new KeyValuePair<int,string>(7,"July"),
		//			new KeyValuePair<int,string>(8,"August"),
		//			new KeyValuePair<int,string>(9,"September"),
		//			new KeyValuePair<int,string>(10,"October"),
		//			new KeyValuePair<int,string>(11,"November"),
		//			new KeyValuePair<int,string>(12,"December")
		//		};
		//	// Get all departments in a loop and make dataset dynamic
		//		var dataset1 = new ChartLabelData
		//		{
		//			backgroundColor = "rgb(0,255,0)",
		//			borderColor = "rgb(0,128,0)",
		//			pointBackgroundColor = "rgb(0,128,0)",
		//			pointBorderWidth = "1",
		//			label = "Completed",
		//			yAxisID = "y-axis-1"
		//		};

		//		var data1 = new List<double>();
		//		foreach (var label in labels)
		//		{
		//			var month = results.Where(x => x.Month == label.Key).FirstOrDefault();
		//			if (month != null)
		//			{
		//				var totalData = results.Where(x => x.Month == label.Key).FirstOrDefault().Count;
		//				data1.Add(totalData);
		//			}
		//			else
		//			{
		//				data1.Add(0);
		//			}
		//		}

		//		dataset1.data = data1.ToArray();

		//		var dataset2 = new ChartLabelData
		//		{
		//			backgroundColor = "rgb(255,0,0)",
		//			borderColor = "rgb(128,0,0)",
		//			pointBackgroundColor = "rgb(128,0,0)",
		//			pointBorderWidth = "1",
		//			label = "Planned",
		//			yAxisID = "y-axis-1"
		//		};

		//		var result1 = (from mr in _managementReviewRepository.GetAll()
		//					   where mr.IsCompleted == false
		//					   group mr by new { mr.CreationTime.Month , mr.OrganizationUnitId } into bGroup
		//					   orderby bGroup.Key.Month
		//					   select new
		//					   {
		//						   Count = bGroup.Count(),
		//						   Month = bGroup.Key.Month,
		//						   Department = bGroup.Key.OrganizationUnitId

		//					   }
		//						  ).ToList();

		//	var data2 = new List<double>();
		//		foreach (var label in labels)
		//		{
		//			var month = result1.Where(x => x.Month == label.Key).FirstOrDefault();
		//			if (month != null)
		//			{
		//				var totalData = result1.Where(x => x.Month == label.Key).FirstOrDefault().Count;
		//				data2.Add(totalData);
		//			}
		//			else
		//			{
		//				data2.Add(0);
		//			}
		//		}

		//		dataset2.data = data2.ToArray();

		//		chartData.labels = labels.Select(x => x.Value).ToArray();
		//		chartData.dataSets = new[] { dataset1, dataset2 };
		//		var json = new
		//		{
		//			chartData = new
		//			{
		//				chartData.labels,
		//				datasets = chartData.dataSets.Select(x => new
		//				{
		//					x.borderColor,
		//					x.backgroundColor,
		//					x.pointBorderColor,
		//					x.pointBackgroundColor,
		//					x.label,
		//					x.data

		//				})
		//			}

		//		};
		//		return json;
					
		//}

		public async Task<GetManagementReviewAgendaForEditOutput> GetManagementReviewAgendaForEdit(EntityDto input)
		{
			var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync(input.Id);

			var output = new GetManagementReviewAgendaForEditOutput { ManagementReviewAgenda = ObjectMapper.Map<CreateOrEditManagementReviewAgendaDto>(managementReviewAgenda) };

			return output;
		}



		public async Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input)
		{
            if (input.Id == null)
            {
              return  await Create(input);
            }
            else
            {
             return   await Update(input);
            }
					

		}
		public async Task<IEnumerable<Employee>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
              
            }
            return result;

        }

        //var calendar = new Calendar();

        //var icalEvent = new CalendarEvent
        //{
        //	Summary = "Title of event",
        //	Description = "Description for event",
        //	// 15th of march 2021 12 o'clock.
        //	Start = new CalDateTime(2021, 3, 15, 12, 0, 0),
        //	// Ends 3 hours later.
        //	End = new CalDateTime(2021, 3, 15, 15, 0, 0)
        //};

        //calendar.Events.Add(icalEvent);

        //  var iCalSerializer = new CalendarSerializer();
        //string result = iCalSerializer.SerializeToString(calendar);

        //  return File(Encoding.ASCII.GetBytes(result), "calendar/text", "calendar.ics");

        [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Create)]
		protected virtual async Task<int> Create(CreateOrEditManagementReviewDto input)
		{
		

				input.StartTime = DateTime.ParseExact(input.StartTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
				input.EndTime = DateTime.ParseExact(input.EndTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
            //input.IsNotify = true;
            //input.NotificationDate = DateTime.Now;
            //input.Notification = "Meeting Notification";
                 input.Status = 1;
                var managementReview = ObjectMapper.Map<ManagementReview>(input);


				if (AbpSession.TenantId != null)
				{
					managementReview.TenantId = (int?)AbpSession.TenantId;
				}


				var id = await _managementReviewRepository.InsertOrUpdateAndGetIdAsync(managementReview);

				foreach (var itm in input.Agenda)
				{
					itm.ManagementReviewId = id;
					var Agenda = ObjectMapper.Map<ManagementReviewAgenda>(itm);
					if (AbpSession.TenantId != null)
					{
						Agenda.TenantId = (int?)AbpSession.TenantId;
					}
					await _managementReviewAgendaRepository.InsertOrUpdateAsync(Agenda);
				}

			foreach (var itm in input.Invitess)
			{
				var MeetingAttendee = new MeetingAttendee();
				if (AbpSession.TenantId != null)
				{
					MeetingAttendee.TenantId = (int?)AbpSession.TenantId;
				}
				MeetingAttendee.ManagementReviewId = id;
				MeetingAttendee.UserId = itm;
				await _meetingAttendeeRepository.InsertAsync(MeetingAttendee);
			}
			//await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
			//{
			//	TenantId = (int?)AbpSession.TenantId,
			//	UserIds = input.Invitess,
			//	ManagementReview = input,
			//	UserId = AbpSession.UserId
			//});
			return id;
			
		}

		[AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		protected virtual async Task<int> Update(CreateOrEditManagementReviewDto input)
		{
			
				var managementReview = await _managementReviewRepository.FirstOrDefaultAsync((int)input.Id);
				input.StartTime = DateTime.ParseExact(input.StartTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
				input.EndTime = DateTime.ParseExact(input.EndTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
				if (input.IsCompleted)
				{
					input.CompletedDate = DateTime.Now;
				input.Status = 3;
				}
            //input.NotificationDate = DateTime.Now;
            if (AbpSession.TenantId != null)
            {
                input.TenantId = (int?)AbpSession.TenantId;
            }
            ObjectMapper.Map(input, managementReview);

				//var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
				//var mailMessage = new StringBuilder();

			//	var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

			//	mailMessage = await _userEmailer.RepalceBody(input.TemplateMRM, AbpSession.TenantId);
			if (input.IsMeeting)
			{
                input.Notification = "Meeting Notification";
                await _meetingAttendeeRepository.DeleteAsync(x => x.ManagementReviewId == input.Id);

				if (input.Invitess != null)
				{
					foreach (var itm in input.Invitess)
					{
						var MeetingAttendee = new MeetingAttendee();
						if (AbpSession.TenantId != null)
						{
							MeetingAttendee.TenantId = (int?)AbpSession.TenantId;
						}
						MeetingAttendee.ManagementReviewId = (int)input.Id;
						MeetingAttendee.UserId = itm;
						await _meetingAttendeeRepository.InsertAsync(MeetingAttendee);
                      
                        //Attendee attendee = new Attendee();
                        //var user = await UserManager.GetUserByIdAsync(itm);
                        ////await _userEmailer.(
                        //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A meeting has been Renotified", NotificationSeverity.Info);
                        //MailMessage mail = new MailMessage
                        //{
                        //	Subject = "Meeting Minutes",
                        //	Body = mailMessage.ToString(),
                        //	IsBodyHtml = true,
                        //	To = { user.EmailAddress },
                        //	From = new MailAddress(usermain.EmailAddress)
                        //};



                        //await _emailSender.SendAsync(mail);


                    }
                    //await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    //{
                    //    TenantId = (int?)AbpSession.TenantId,
                    //    UserIds = input.Invitess,
                    //    ManagementReview = input,
                    //    UserId = AbpSession.UserId
                    //});
                }
			}
			else
			{
                	await _managementReviewParticipantRepository.HardDeleteAsync(x => x.ManagementReviewId == input.Id);
              //  input.Notification = "Minutes Notification";

                if (input.Participant != null)
				{
					foreach (var itm in input.Participant)
					{
						var ManagementReviewParticipant = new ManagementReviewParticipant();
						if (AbpSession.TenantId != null)
						{
							ManagementReviewParticipant.TenantId = (int?)AbpSession.TenantId;
						}
						ManagementReviewParticipant.ManagementReviewId = (int)input.Id;
						ManagementReviewParticipant.ParticipantId = Convert.ToInt32(itm);
						await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);

						//Attendee attendee = new Attendee();
						//var user = await UserManager.GetUserByIdAsync(itm);
						////await _userEmailer.(
						//await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A meeting has been Renotified", NotificationSeverity.Info);
						//MailMessage mail = new MailMessage
						//{
						//	Subject = "Meeting Minutes",
						//	Body = mailMessage.ToString(),
						//	IsBodyHtml = true,
						//	To = { user.EmailAddress },
						//	From = new MailAddress(usermain.EmailAddress)
						//};



						//await _emailSender.SendAsync(mail);


					}
                    //await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    //{
                    //    TenantId = (int?)AbpSession.TenantId,
                    //    UserIds = input.Participant,
                    //    ManagementReview = input,
                    //    UserId = AbpSession.UserId
                    //});
                }
			}

				//await _managementReviewAgendaRepository.HardDeleteAsync(x => x.ManagementReviewId == input.Id);

				foreach (var itm in input.Agenda)
				{
					itm.ManagementReviewId = (int)input.Id;
					var Agenda = ObjectMapper.Map<ManagementReviewAgenda>(itm);
					if (AbpSession.TenantId != null)
					{
						Agenda.TenantId = (int?)AbpSession.TenantId;
					}
					await _managementReviewAgendaRepository.InsertOrUpdateAsync(Agenda);
				}

				return (int)input.Id;
			
		}

   //     public async Task Renotify(EntityDto input)
   //     {

   //         string htmlContent=null;

   //             var managementReview = await _managementReviewRepository.FirstOrDefaultAsync((int)input.Id);
			//if (managementReview.IsCompleted)
			//{
   //             //var memberparticipent = (from mp in _managementReviewParticipantRepository.GetAll()
   //             //                         where mp.ManagementReviewId == input.Id
   //             //                         select (long)mp.ParticipantId).ToList();

   //             var viewModel = (from o in _managementReviewRepository.GetAll().Include(c => c.ManagementReviewAgendas)
   //                                  //  join o1 in _managementReviewAgendaRepository.GetAll() on o.Id equals o1.ManagementReviewId

   //                              let Agenda = from a in _managementReviewAgendaRepository.GetAll()
   //                                           where a.ManagementReviewId == o.Id
   //                                           select a
   //                              let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
   //                                                join o2 in _lookup_userRepository.GetAll() on o1.ParticipantId equals o2.Id
   //                                                where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
   //                                                select o2
   //                              //let Minutes = from a in _managementReviewAgendaRepository.GetAll()
   //                              //              join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
   //                              //              where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
   //                              //              select m
   //                              let Task = from a in _agendaMinuteRepository.GetAll()
   //                                         join m in _todolistRepository.GetAll() on a.Id equals m.MasterRecordId
   //                                         where m.ModuleId == 1 && m.MasterRecordId == a.Id && o.ManagementReviewAgendas.Any(c => c.Id == a.AgendaId)
   //                                         select m

   //                              where o.Id == input.Id
   //                              select new GetManagementReviewForViewDto()
   //                              {
   //                                  ManagementReview = new ManagementReviewDto
   //                                  {
   //                                      Objective = o.Objective,
   //                                      StartTime = o.StartTime,
   //                                      EndTime = o.EndTime,
   //                                      TenantId=o.TenantId,
   //                                      MeetingLocation = o.MeetingLocation,
   //                                      MeetingType = (from o1 in _lookup_ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
   //                                      OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
   //                                  },
   //                                  Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
   //                                  Participant = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
   //                                 // Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
   //                                  Task = ObjectMapper.Map<List<TodolistDto>>(Task.Include(c => c.AssignedToFk))

   //                              }).ToList();

   //             if (viewModel.Count() > 0)
   //             {
   //                 foreach (var itm in viewModel)
   //                 {
   //                     var htmlBuilder = new StringBuilder();

   //                     htmlBuilder.AppendLine(@"<div data-size=""A4"" class=""templateMRM"">");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""d-flex align-items-center mb-5"">");
   //                     htmlBuilder.AppendLine(@"                <h2 class=""keep-print-font fw-500 mb-0 text-primary flex-1 position-relative"">");
   //                     htmlBuilder.AppendLine(@"                    <img src=""https://mynextlevel.online/TenantCustomization/GetLogo?tenantId=" + itm.ManagementReview.TenantId + @""" width=""150"" height=""55"" alt=""Next Level"">");
   //                     htmlBuilder.AppendLine(@"                    <small class=""text-muted mb-0 fs-xs""></small>");
   //                     htmlBuilder.AppendLine(@"                </h2>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"            <h3 class=""fw-300 display-4 fw-500 color-primary-600 keep-print-font pt-4 l-h-n m-0"">");
   //                     htmlBuilder.AppendLine(@"                " + L("MeetingMinutes"));
   //                     htmlBuilder.AppendLine(@"            </h3>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12 d-flex"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""table-responsive"">");
   //                     htmlBuilder.AppendLine(@"                <table class=""table table-clean table-sm align-self-end"">");
   //                     htmlBuilder.AppendLine(@"                    <tbody>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Objective") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.Objective + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetingType") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.MeetingType + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Department") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.OrganizationUnit + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetingDate") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.StartTime.ToString("ddd, dd MMM yyy") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Starttime") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.StartTime.ToString("hh:mm tt") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Endtime") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.EndTime.ToString("hh:mm tt") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Duration") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" +
   //                         (itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours == 0
   //                             ? itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes + " Minutes"
   //                             : (itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes == 0
   //                                 ? itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours + " Hour"
   //                                 : itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours + ":" + itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes + " Hours")) +
   //                         @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetinglocationOrMeetinglink") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.MeetingLocation + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                    </tbody>");
   //                     htmlBuilder.AppendLine(@"                </table>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""table"">");
   //                     htmlBuilder.AppendLine(@"                <table class=""table mt-5"">");
   //                     htmlBuilder.AppendLine(@"                    <thead class=""bg-primary-500"">");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <th class=""""> " + L("Thismeetingcoveredthefollowingkeytopics") + " : " + L("MeetingAgenda") + @"</th>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                    </thead>");
   //                     htmlBuilder.AppendLine(@"                    <tbody>");
   //                     int i = 1;
   //                     foreach (var itma in itm.Agenda)
   //                     {
   //                         htmlBuilder.AppendLine(@"                        <tr>");
   //                         htmlBuilder.AppendLine(@"                            <td class=""""><strong>" + i + "- " + itma.MeetingAgenda + @"</strong></td>");
   //                       //  foreach (var itmb in itm.Minutes)
   //                       //  {
   //                             if (itma.Notes !=null)
   //                             {
   //                                 htmlBuilder.AppendLine(@"                        <tr>");
   //                                 htmlBuilder.AppendLine(@"                            <td class="""">" + itma.Notes + @"</td>");
   //                                 htmlBuilder.AppendLine(@"                        </tr>");
   //                             }
   //                        // }
   //                         htmlBuilder.AppendLine(@"                        </tr>");
   //                         i++;
   //                     }
   //                     htmlBuilder.AppendLine(@"                    </tbody>");
   //                     htmlBuilder.AppendLine(@"                </table>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     if (itm.Task.Count > 0)
   //                     {
   //                         htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                         htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                         htmlBuilder.AppendLine(@"            <div class=""table"">");
   //                         htmlBuilder.AppendLine(@"                <table class=""table mt-5"">");
   //                         htmlBuilder.AppendLine(@"                    <thead class=""bg-primary-500"">");
   //                         htmlBuilder.AppendLine(@"                        <tr>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("TaskTitle") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("TaskDetail") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("DueDate") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("TaskStatus") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("TaskPriority") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                            <th>" + L("AssignedTo") + @"</th>");
   //                         htmlBuilder.AppendLine(@"                        </tr>");
   //                         htmlBuilder.AppendLine(@"                    </thead>");
   //                         htmlBuilder.AppendLine(@"                    <tbody>");
   //                         foreach (var itms in itm.Task)
   //                         {
   //                             htmlBuilder.AppendLine(@"                        <tr>");
   //                             htmlBuilder.AppendLine(@"                            <td class=""""><strong>" + itms.Title + @"</strong></td>");
   //                             htmlBuilder.AppendLine(@"                            <td class="""">" + itms.Description + @"</td>");
   //                             htmlBuilder.AppendLine(@"                            <td class="""">" + itms.DueDate.Value.ToString("dd/MM/yyyy") + @"</td>");
   //                             htmlBuilder.AppendLine(@"                            <td class="""">" + (itms.Status == 1 ? "New" : itms.Status == 2 ? "In Progress" : itms.Status == 3 ? "On Hold" : "Completed") + @"</td>");
   //                             htmlBuilder.AppendLine(@"                            <td class="""">" + (itms.Priority == 1 ? "Low" : itms.Priority == 2 ? "Medium" : itms.Priority == 3 ? "High" : "Urgent") + @"</td>");
   //                             htmlBuilder.AppendLine(@"                            <td class="""">" + itms.AssignedToFk.FullName + @"</td>");
   //                             htmlBuilder.AppendLine(@"                        </tr>");
   //                         }
   //                         htmlBuilder.AppendLine(@"                    </tbody>");
   //                         htmlBuilder.AppendLine(@"                </table>");
   //                         htmlBuilder.AppendLine(@"            </div>");
   //                         htmlBuilder.AppendLine(@"        </div>");
   //                         htmlBuilder.AppendLine(@"    </div>");
   //                     }
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-md-2"">");
   //                     htmlBuilder.AppendLine(@"            <label for=""ManagementReview_StartTime""><strong> " + L("Attendees") + @":</strong></label>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-md-10"">");
   //                     foreach (var itma in itm.Participant)
   //                     {
   //                         var profilePicture = "https://mynextlevel.online/Profile/GetProfilePictureByUser?userId=" + itma.Id + "&profilePictureId=" + itma.ProfilePictureId;
   //                         htmlBuilder.AppendLine(@"            <a href=""#"" class=""btn-m-s"">");
   //                         htmlBuilder.AppendLine(@"                <img src=""" + profilePicture + @""" class=""profile-image-sm rounded-circle"" alt=""aa"" />" + itma.Name + " " + itma.Surname);
   //                         htmlBuilder.AppendLine(@"            </a>");
   //                     }
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"</div>");

   //                      htmlContent = htmlBuilder.ToString();
   //                     // Do something with htmlContent, e.g., render it to a view or return as a response  
   //                 }
   //             }
   //             await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
   //             {
   //                 TenantId = (int?)AbpSession.TenantId,
   //                 UserIds = viewModel.FirstOrDefault().Participant.Select(c=>c.Id).ToList(),
   //                 Template= htmlContent,
   //                 ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(managementReview),
   //                 UserId = AbpSession.UserId
   //             });
   //         }

			//else
			//{

                
   //             var viewModel = (from o in _managementReviewRepository.GetAll()
   //                              let Agenda = from a in _managementReviewAgendaRepository.GetAll()
   //                                           where a.ManagementReviewId == o.Id
   //                                           select a
   //                              let Invitees = from o1 in _meetingAttendeeRepository.GetAll()
   //                                             join o2 in _lookup_userRepository.GetAll() on o1.UserId equals o2.Id
   //                                             where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
   //                                             select o2
   //                                             //let Minutes = from a in _managementReviewAgendaRepository.GetAll()
   //                                             //              join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
   //                                             //              where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
   //                                             //              select m
   //                                             //let Task = from a in _agendaMinuteRepository.GetAll()
   //                                             //           join m in _agendaTaskRepository.GetAll() on a.Id equals m.MasterRecordId
   //                                             //           where m.ModuleId == 1
   //                                             //           select m

   //                              where o.Id == input.Id
   //                              select new GetManagementReviewForViewDto()
   //                              {
   //                                  ManagementReview = new ManagementReviewDto
   //                                  {
   //                                      Objective = o.Objective,
   //                                      StartTime = o.StartTime,
   //                                      EndTime = o.EndTime,
   //                                      TenantId = o.TenantId,
   //                                      MeetingLocation = o.MeetingLocation,
   //                                      MeetingType = (from o1 in _lookup_ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
   //                                      OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
   //                                  },
   //                                  Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
   //                                  Invitee = ObjectMapper.Map<List<UserLoginInfoDto>>(Invitees),
   //                                  //   Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
   //                                  //Task= ObjectMapper.Map<List<AgendaTaskDto>>(Task)

   //                              }).ToList();

   //             if (viewModel.Count() > 0)
   //             {
   //                 foreach (var itm in viewModel)
   //                 {
   //                     var htmlBuilder = new StringBuilder();

   //                     htmlBuilder.AppendLine(@"<div data-size=""A4"" id=""tempMRM"" class=""templateMRM"">");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""d-flex align-items-center mb-5"">");
   //                     htmlBuilder.AppendLine(@"                <h2 class=""keep-print-font fw-500 mb-0 text-primary flex-1 position-relative"">");
   //                     htmlBuilder.AppendLine(@"                    <img src=""https://mynextlevel.online/TenantCustomization/GetLogo?tenantId=" + itm.ManagementReview.TenantId + @""" width=""150"" height=""55"" alt=""Next Level"">");
   //                     htmlBuilder.AppendLine(@"                    <small class=""text-muted mb-0 fs-xs""></small>");
   //                     htmlBuilder.AppendLine(@"                </h2>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"            <h3 class=""fw-300 display-4 fw-500 color-primary-600 keep-print-font pt-4 l-h-n m-0"">");
   //                     htmlBuilder.AppendLine(@"                " + L("MeetingNotification"));
   //                     htmlBuilder.AppendLine(@"            </h3>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12 d-flex"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""table-responsive"">");
   //                     htmlBuilder.AppendLine(@"                <table class=""table table-clean table-sm align-self-end"">");
   //                     htmlBuilder.AppendLine(@"                    <tbody>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Objective") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.Objective + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetingType") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.MeetingType + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Department") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.OrganizationUnit + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetingDate") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.StartTime.ToString("ddd, dd MMM yyy") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Starttime") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.StartTime.ToString("hh:mm tt") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Endtime") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.EndTime.ToString("hh:mm tt") + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("Duration") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" +
   //                         (itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours == 0
   //                             ? itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes + " Minutes"
   //                             : (itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes == 0
   //                                 ? itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours + " Hour"
   //                                 : itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Hours + ":" + itm.ManagementReview.EndTime.Subtract(itm.ManagementReview.StartTime).Minutes + " Hours")) +
   //                         @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <td><strong>" + L("MeetinglocationOrMeetinglink") + @":</strong></td>");
   //                     htmlBuilder.AppendLine(@"                            <td>" + itm.ManagementReview.MeetingLocation + @"</td>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                    </tbody>");
   //                     htmlBuilder.AppendLine(@"                </table>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                     htmlBuilder.AppendLine(@"            <div class=""table-responsive"">");
   //                     htmlBuilder.AppendLine(@"                <table class=""table mt-5"">");
   //                     htmlBuilder.AppendLine(@"                    <thead class=""bg-primary-500"">");
   //                     htmlBuilder.AppendLine(@"                        <tr>");
   //                     htmlBuilder.AppendLine(@"                            <th class=""""> " + L("Thismeetingwillcoverthefollowingkeytopics") + " : " + L("MeetingAgenda") + @"</th>");
   //                     htmlBuilder.AppendLine(@"                        </tr>");
   //                     htmlBuilder.AppendLine(@"                    </thead>");
   //                     htmlBuilder.AppendLine(@"                    <tbody>");
   //                     int i = 1;
   //                     foreach (var itma in itm.Agenda)
   //                     {
   //                         htmlBuilder.AppendLine(@"                        <tr>");
   //                         htmlBuilder.AppendLine(@"                            <td class=""""><strong>" + i + "- " + itma.MeetingAgenda + @"</strong></td>");
   //                         // The commented part in the original Razor code is not included here  
   //                         htmlBuilder.AppendLine(@"                        </tr>");
   //                         i++;
   //                     }
   //                     htmlBuilder.AppendLine(@"                    </tbody>");
   //                     htmlBuilder.AppendLine(@"                </table>");
   //                     htmlBuilder.AppendLine(@"            </div>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row mt-3"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-md-2"">");
   //                     htmlBuilder.AppendLine(@"            <label for=""ManagementReview_StartTime""><strong> " + L("Invitees") + @":</strong></label>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-md-10"">");
   //                     foreach (var itma in itm.Invitee)
   //                     {
   //                         var profilePicture = "https://mynextlevel.online/Profile/GetProfilePictureByUser?userId=" + itma.Id + "&profilePictureId=" + itma.ProfilePictureId;
   //                         htmlBuilder.AppendLine(@"            <a href=""#"" class=""btn-m-s"">");
   //                         htmlBuilder.AppendLine(@"                <img src=""" + profilePicture + @""" class=""profile-image-sm rounded-circle"" alt=""aa"" />" + itma.Name + " " + itma.Surname);
   //                         htmlBuilder.AppendLine(@"            </a>");
   //                     }
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"    <div class=""row"">");
   //                     htmlBuilder.AppendLine(@"        <div class=""col-sm-12"">");
   //                     htmlBuilder.AppendLine(@"            <p class=""py-3 text-primary"">");
   //                     htmlBuilder.AppendLine(@"                Thank you for your time. Your presence is essential, however if you are unable to attend, please inform me.");
   //                     htmlBuilder.AppendLine(@"                <br>");
   //                     htmlBuilder.AppendLine(@"                Please make sure to be on time and prepared for the discussions as you always do.");
   //                     htmlBuilder.AppendLine(@"            </p>");
   //                     htmlBuilder.AppendLine(@"            <p class=""mt-2 text-muted mb-0"">");
   //                     htmlBuilder.AppendLine(@"                This notification will automatically be added to your calendar.");
   //                     htmlBuilder.AppendLine(@"            </p>");
   //                     htmlBuilder.AppendLine(@"        </div>");
   //                     htmlBuilder.AppendLine(@"    </div>");
   //                     htmlBuilder.AppendLine(@"</div>");

   //                      htmlContent = htmlBuilder.ToString();
   //                     // Do something with htmlContent, e.g., render it to a view or return as a response  
   //                 }
   //             }
   //             await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
   //             {
   //                 TenantId = (int?)AbpSession.TenantId,
   //                 UserIds = viewModel.FirstOrDefault().Invitee.Select(c=>c.Id).ToList(),
   //                 Template= htmlContent,
   //                 ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(managementReview),
   //                 UserId = AbpSession.UserId
   //             });
   //         }
				
			//	//var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
			//	//var mailMessage = new StringBuilder();


			//	//mailMessage = await _userEmailer.RepalceBody(managementReview.TemplateMRM, AbpSession.TenantId);
			//	//foreach (var itm in memberparticipent)
			//	//{
			//	//	Attendee attendee = new Attendee();
			//	//	var user = await UserManager.GetUserByIdAsync(itm.ParticipantId);
			//	//	//await _userEmailer.(
			//	//	await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A meeting has been Renotified", NotificationSeverity.Info);
			//	//	MailMessage mail = new MailMessage
			//	//	{
			//	//		Subject = managementReview.Objective + " Notification",
			//	//		Body = mailMessage.ToString(),
			//	//		IsBodyHtml = true,
			//	//		To = { user.EmailAddress },
			//	//		From = new MailAddress(usermain.EmailAddress)
			//	//	};



			//	//	await _emailSender.SendAsync(mail);
			//	//}



			//	managementReview.NotificationDate = DateTime.Now;
			//	await _managementReviewRepository.UpdateAsync(managementReview);
			
   //     }

        public async Task<object> Update(EntityDto input)
        {
			

				var managementReviewAgenda = await _managementReviewRepository.FirstOrDefaultAsync(input.Id);
				var agenda = (from a in _managementReviewRepository.GetAll()
							  join a1 in _managementReviewAgendaRepository.GetAll() on a.Id equals a1.ManagementReviewId
							  where a.Id == input.Id
							  select a1).ToList();
				//int i = 0;
				//foreach (var itm in agenda)
				//{
				//	var j = (from m in _agendaMinuteRepository.GetAll()
				//			 where m.AgendaId == itm.Id
				//			 select m).Count();
				//	i = i + j;
				//}

				managementReviewAgenda.Progress = agenda.Where(c=>c.Notes!=null).Count() * 100 / agenda.Count;
				await _managementReviewRepository.UpdateAsync(managementReviewAgenda);

				return managementReviewAgenda;
			
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Delete)]
		public async Task Delete(EntityDto input)
		{
			

				var memberparticipent = (from mp in _managementReviewParticipantRepository.GetAll()
										 where mp.ManagementReviewId == input.Id
										 select mp).ToList();
				var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

				foreach (var itm in memberparticipent)
				{
					Attendee attendee = new Attendee();
					var user = await UserManager.GetUserByIdAsync(itm.ParticipantId);
					//await _userEmailer.(
					//await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A meeting has been cancelled", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Ameetinghasbeencancelled", GRCConsts.LocalizationSourceName), null, Abp.Notifications.NotificationSeverity.Info);

                MailMessage mail = new MailMessage
					{
						Subject = "Meeting Notification",
						Body = "This meeting is cancelled",
						IsBodyHtml = true,
						To = { user.EmailAddress },
						From = new MailAddress(usermain.EmailAddress)
					};



					await _emailSender.SendAsync(mail);
				}




				await _managementReviewRepository.DeleteAsync(input.Id);
			
		}
		[AbpAuthorize(AppPermissions.Pages_ManagementReviews)]
		public async Task<List<ManagementReviewLTMeetingTypeLookupTableDto>> GetAllLTMeetingTypeForTableDropdown()
		{
			return await _lookup_ltMeetingTypeRepository.GetAll()
				.Select(ltMeetingType => new ManagementReviewLTMeetingTypeLookupTableDto
				{
					Id = ltMeetingType.Id,
					DisplayName = ltMeetingType == null || ltMeetingType.MeetingTypeName == null ? "" : ltMeetingType.MeetingTypeName.ToString()
				}).ToListAsync();
		}

		public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
		{
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();

            return selectListItems;
        }

		[AbpAuthorize(AppPermissions.Pages_ManagementReviews)]
		public async Task<List<ManagementReviewLTMonitoringFrequencyLookupTableDto>> GetAllLTMonitoringFrequencyForTableDropdown()
		{
			return await _lookup_ltMonitoringFrequencyRepository.GetAll()
				.Select(ltMonitoringFrequency => new ManagementReviewLTMonitoringFrequencyLookupTableDto
				{
					Id = ltMonitoringFrequency.Id,
					DisplayName = ltMonitoringFrequency == null || ltMonitoringFrequency.FrequencyName == null ? "" : ltMonitoringFrequency.FrequencyName.ToString()
				}).ToListAsync();
		}

		public class Attendee
		{
			public string AttendeeName { get; set; }
			public string AttendeeEmail { get; set; }
		}


		public async Task<dynamic> MRMByDepartmentChart()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("MRMByDepartmentChart", parameters);

			return data;

		}
		public async Task<dynamic> MRMByMeetingTypeChart()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("MRMByMeetingTypeChart", parameters);

			return data;

		}
		public async Task<dynamic> ByMeetingTypeCount()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByMeetingTypeCount", parameters);

			return data;

		}

	}
}