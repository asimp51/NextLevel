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
using GRC.Authorization.Users;
using GRC.Notifications;
using Abp.Notifications;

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


		public ManagementReviewsAppService(UserManager userManager,IAppNotifier appNotifier,IUserEmailer userEmailer,IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<AgendaMinute> agendaMinuteRepository, IRepository<ManagementReview> managementReviewRepository, IManagementReviewsExcelExporter managementReviewsExcelExporter, IRepository<LTMeetingType, int> lookup_ltMeetingTypeRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<LTMonitoringFrequency, int> lookup_ltMonitoringFrequencyRepository)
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
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;

		}

		public async Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input)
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

									//join o3 in _lookup_ltMonitoringFrequencyRepository.GetAll() on o.MonitoringFrequencyId equals o3.Id into j3
									//from s3 in j3.DefaultIfEmpty()

									select new GetManagementReviewForViewDto()
									{
										ManagementReview = new ManagementReviewDto
										{
											Objective=o.Objective,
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
											Id = o.Id
										},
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

			return output;
		}

		public async Task<GetManagementReviewAgendaForViewDto> GetChartDataWithDepatment(int id)
		{
			var managementReviewAgenda = await _managementReviewAgendaRepository.GetAsync(id);

			var output = new GetManagementReviewAgendaForViewDto { ManagementReviewAgenda = ObjectMapper.Map<ManagementReviewAgendaDto>(managementReviewAgenda) };

			return output;
		}

		public async Task<object> GetChartDataWithStatus(EntityDto input)
		{
			
				var results = (from mr in _managementReviewRepository.GetAll()
							   where mr.IsCompleted ==true
							   group mr by mr.CreationTime.Month into bGroup
							   orderby bGroup.Key
							   select new
							   {
								   Count = bGroup.Count(),
								   Month = bGroup.Key
							   }
								  ).ToList();
				var chartData = new ChartDataStructure();
				var labels = new List<KeyValuePair<int, string>> {
					new KeyValuePair<int,string>(1,"January"),
					new KeyValuePair<int,string>(2,"February"),
					new KeyValuePair<int,string>(3,"March"),
					new KeyValuePair<int,string>(4,"April"),
					new KeyValuePair<int,string>(5,"May"),
					new KeyValuePair<int,string>(6,"June"),
					new KeyValuePair<int,string>(7,"July"),
					new KeyValuePair<int,string>(8,"August"),
					new KeyValuePair<int,string>(9,"September"),
					new KeyValuePair<int,string>(10,"October"),
					new KeyValuePair<int,string>(11,"November"),
					new KeyValuePair<int,string>(12,"December")
				};
			// Get all departments in a loop and make dataset dynamic
				var dataset1 = new ChartLabelData
				{
					backgroundColor = "rgb(0,255,0)",
					borderColor = "rgb(0,128,0)",
					pointBackgroundColor = "rgb(0,128,0)",
					pointBorderWidth = "1",
					label = "Completed",
					yAxisID = "y-axis-1"
				};

				var data1 = new List<double>();
				foreach (var label in labels)
				{
					var month = results.Where(x => x.Month == label.Key).FirstOrDefault();
					if (month != null)
					{
						var totalData = results.Where(x => x.Month == label.Key).FirstOrDefault().Count;
						data1.Add(totalData);
					}
					else
					{
						data1.Add(0);
					}
				}

				dataset1.data = data1.ToArray();

				var dataset2 = new ChartLabelData
				{
					backgroundColor = "rgb(255,0,0)",
					borderColor = "rgb(128,0,0)",
					pointBackgroundColor = "rgb(128,0,0)",
					pointBorderWidth = "1",
					label = "Planned",
					yAxisID = "y-axis-1"
				};

				var result1 = (from mr in _managementReviewRepository.GetAll()
							   where mr.IsCompleted == false
							   group mr by new { mr.CreationTime.Month , mr.OrganizationUnitId } into bGroup
							   orderby bGroup.Key.Month
							   select new
							   {
								   Count = bGroup.Count(),
								   Month = bGroup.Key.Month,
								   Department = bGroup.Key.OrganizationUnitId

							   }
								  ).ToList();

			var data2 = new List<double>();
				foreach (var label in labels)
				{
					var month = result1.Where(x => x.Month == label.Key).FirstOrDefault();
					if (month != null)
					{
						var totalData = result1.Where(x => x.Month == label.Key).FirstOrDefault().Count;
						data2.Add(totalData);
					}
					else
					{
						data2.Add(0);
					}
				}

				dataset2.data = data2.ToArray();

				chartData.labels = labels.Select(x => x.Value).ToArray();
				chartData.dataSets = new[] { dataset1, dataset2 };
				var json = new
				{
					chartData = new
					{
						chartData.labels,
						datasets = chartData.dataSets.Select(x => new
						{
							x.borderColor,
							x.backgroundColor,
							x.pointBorderColor,
							x.pointBackgroundColor,
							x.label,
							x.data

						})
					}

				};
				return json;
					
		}

		[AbpAuthorize(AppPermissions.Pages_ManagementReviewAgendas_Edit)]
		public async Task<GetManagementReviewAgendaForEditOutput> GetManagementReviewAgendaForEdit(EntityDto input)
		{
			var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync(input.Id);

			var output = new GetManagementReviewAgendaForEditOutput { ManagementReviewAgenda = ObjectMapper.Map<CreateOrEditManagementReviewAgendaDto>(managementReviewAgenda) };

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
			input.IsNotify = true;
			var managementReview = ObjectMapper.Map<ManagementReview>(input);


			if (AbpSession.TenantId != null)
			{
				managementReview.TenantId = (int?)AbpSession.TenantId;
			}


			var id = await _managementReviewRepository.InsertOrUpdateAndGetIdAsync(managementReview);
			var memberparticipent = (from mp in _managementReviewParticipantRepository.GetAll()
									 where mp.ManagementReviewId == id
									 select mp).ToList();
			if (memberparticipent != null)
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
			foreach(var itm in input.Participant)
            {
				var user = await UserManager.GetUserByIdAsync(itm);
				//await _userEmailer.(
				await _appNotifier.SendMessageAsync(user.ToUserIdentifier(),"Hello", NotificationSeverity.Info);

			}
			return id;
		}



		[AbpAuthorize(AppPermissions.Pages_ManagementReviews_Create)]
		protected virtual async Task Create(CreateOrEditManagementReviewDto input)
		{
			var managementReview = ObjectMapper.Map<ManagementReview>(input);


			if (AbpSession.TenantId != null)
			{
				managementReview.TenantId = (int?)AbpSession.TenantId;
			}


			await _managementReviewRepository.InsertAsync(managementReview);
		}

		[AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		protected virtual async Task Update(CreateOrEditManagementReviewDto input)
		{
			var managementReview = await _managementReviewRepository.FirstOrDefaultAsync((int)input.Id);
			ObjectMapper.Map(input, managementReview);
		}


        public async Task<object> Update(EntityDto input)
        {
           var managementReviewAgenda = await _managementReviewRepository.FirstOrDefaultAsync(input.Id);
            var agenda = (from a in _managementReviewRepository.GetAll()
								join a1 in _managementReviewAgendaRepository.GetAll() on a.Id equals a1.ManagementReviewId
                                where a.Id == input.Id
                                select a1).ToList();
			int i = 0;
			foreach(var itm in agenda)
            {
				var j = (from m in _agendaMinuteRepository.GetAll()
					 where m.AgendaId == itm.Id
					 select m).Count();
				i = i + j;
            }

            managementReviewAgenda.Progress = i * 100 / agenda.Count;
            await _managementReviewRepository.UpdateAsync(managementReviewAgenda);

            return managementReviewAgenda;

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