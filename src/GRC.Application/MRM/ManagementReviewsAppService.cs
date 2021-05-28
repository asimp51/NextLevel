using GRC.LookUps;
					using System.Collections.Generic;
using Abp.Organizations;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.MRM.Exporting;
using System.Globalization;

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

		public ManagementReviewsAppService(IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<AgendaMinute> agendaMinuteRepository, IRepository<ManagementReview> managementReviewRepository, IManagementReviewsExcelExporter managementReviewsExcelExporter, IRepository<LTMeetingType, int> lookup_ltMeetingTypeRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<LTMonitoringFrequency, int> lookup_ltMonitoringFrequencyRepository)
		{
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
		}

	      public async Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input)
         {
			
			var filteredManagementReviews = _managementReviewRepository.GetAll()
						.Include( e => e.MeetingTypeFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.MonitoringFrequencyFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingLocation.Contains(input.Filter))
						.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
						.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingLocationFilter),  e => e.MeetingLocation == input.MeetingLocationFilter)
						.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
						.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
						.WhereIf(input.IsNotifyFilter > -1,  e => (input.IsNotifyFilter == 1 && e.IsNotify) || (input.IsNotifyFilter == 0 && !e.IsNotify) )
						.WhereIf(input.IsCompletedFilter > -1,  e => (input.IsCompletedFilter == 1 && e.IsCompleted) || (input.IsCompletedFilter == 0 && !e.IsCompleted) )
						.WhereIf(input.MinNotificationDateFilter != null, e => e.NotificationDate >= input.MinNotificationDateFilter)
						.WhereIf(input.MaxNotificationDateFilter != null, e => e.NotificationDate <= input.MaxNotificationDateFilter)
						.WhereIf(input.MinCompletedDateFilter != null, e => e.CompletedDate >= input.MinCompletedDateFilter)
						.WhereIf(input.MaxCompletedDateFilter != null, e => e.CompletedDate <= input.MaxCompletedDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMeetingTypeMeetingTypeNameFilter), e => e.MeetingTypeFk != null && e.MeetingTypeFk.MeetingTypeName == input.LTMeetingTypeMeetingTypeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMonitoringFrequencyFrequencyNameFilter), e => e.MonitoringFrequencyFk != null && e.MonitoringFrequencyFk.FrequencyName == input.LTMonitoringFrequencyFrequencyNameFilter);

			var pagedAndFilteredManagementReviews = filteredManagementReviews
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementReviews = from o in pagedAndFilteredManagementReviews
                         join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.MeetingTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_ltMonitoringFrequencyRepository.GetAll() on o.MonitoringFrequencyId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetManagementReviewForViewDto() {
							ManagementReview = new ManagementReviewDto
							{
                                StartTime = o.StartTime,
                                MeetingLocation = o.MeetingLocation,
                                EndTime = o.EndTime,
                                IsNotify = o.IsNotify,
                                IsCompleted = o.IsCompleted,
                                NotificationDate = o.NotificationDate,
                                CompletedDate = o.CompletedDate,
                                Id = o.Id
							},
                         	LTMeetingTypeMeetingTypeName = s1 == null || s1.MeetingTypeName == null ? "" : s1.MeetingTypeName.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	LTMonitoringFrequencyFrequencyName = s3 == null || s3.FrequencyName == null ? "" : s3.FrequencyName.ToString()
						};

            var totalCount = await filteredManagementReviews.CountAsync();

            return new PagedResultDto<GetManagementReviewForViewDto>(
                totalCount,
                await managementReviews.ToListAsync()
            );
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

		    if (output.ManagementReview.MonitoringFrequencyId != null)
            {
                var _lookupLTMonitoringFrequency = await _lookup_ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)output.ManagementReview.MonitoringFrequencyId);
                output.LTMonitoringFrequencyFrequencyName = _lookupLTMonitoringFrequency?.FrequencyName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		 public async Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input)
         {
            var managementReview = await _managementReviewRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementReviewForEditOutput {ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(managementReview)};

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

		    if (output.ManagementReview.MonitoringFrequencyId != null)
            {
                var _lookupLTMonitoringFrequency = await _lookup_ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)output.ManagementReview.MonitoringFrequencyId);
                output.LTMonitoringFrequencyFrequencyName = _lookupLTMonitoringFrequency?.FrequencyName?.ToString();
            }
			
            return output;
         }

		public async Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input)
		{
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			input.StartTime = DateTime.ParseExact(input.StartTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
			input.EndTime = DateTime.ParseExact(input.EndTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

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
			var memberparticipent = (from mp in _managementReviewParticipantRepository.GetAll()
									 where mp.ManagementReviewId == id
									 select mp).ToList();
			if (memberparticipent.Count !=0)
			{
				foreach (var itm in memberparticipent)
				{

					await _managementReviewParticipantRepository.HardDeleteAsync(itm);
				}
			}
			foreach (var itm in input.Participant)
			{
				var ManagementReviewParticipant = new ManagementReviewParticipant();
				if (AbpSession.TenantId != null)
				{
					ManagementReviewParticipant.TenantId = (int?)AbpSession.TenantId;
				}
				ManagementReviewParticipant.ManagementReviewId = id;
				ManagementReviewParticipant.ParticipantId = itm;
				await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);
			}
			//var agendas = (from mp in _managementReviewAgendaRepository.GetAll()
			//						 where mp.ManagementReviewId == id
			//						 select mp).ToList();
			//if (agendas != null)
			//{
			//	foreach (var itm in agendas)
			//	{

			//		await _managementReviewAgendaRepository.DeleteAsync(itm);
			//	}
			//}
			
			return id;
		}


		//public async Task CreateOrEdit(CreateOrEditManagementReviewDto input)
		//      {
		//         if(input.Id == null){
		//	await Create(input);
		//}
		//else{
		//	await Update(input);
		//}
		//      }

		[AbpAuthorize(AppPermissions.Pages_ManagementReviews_Create)]
		 protected virtual async Task Create(CreateOrEditManagementReviewDto input)
         {
            var managementReview = ObjectMapper.Map<ManagementReview>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementReview.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementReviewRepository.InsertAsync(managementReview);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		 protected virtual async Task Update(CreateOrEditManagementReviewDto input)
         {
            var managementReview = await _managementReviewRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, managementReview);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Delete)]
         public async Task Delete(EntityDto input)
         {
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
							
			[AbpAuthorize(AppPermissions.Pages_ManagementReviews)]
			public async Task<List<ManagementReviewOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new ManagementReviewOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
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
							
    }
}


