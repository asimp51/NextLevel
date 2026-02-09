using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using GRC.Authorization.Users;
using GRC.Notifications;
using Abp.Notifications;
using Abp.Organizations;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MOC;
using GRC.LookUps;

namespace GRC.InternalAudit
{
    public class InternalAuditActivitiesAppService : GRCAppServiceBase, IInternalAuditActivitiesAppService
    {
		 private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
		private readonly IRepository<InternalAuditActivityAuditor> _internalAuditActivityAuditorRepository;
		private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;
		private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
		private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
		private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
		private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		private readonly IRepository<User, long> _userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        
        public InternalAuditActivitiesAppService(IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<User, long> userRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,UserManager userManager,IAppNotifier appNotifier, IUserEmailer userEmailer,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<InternalAuditActivity> internalAuditActivityRepository ) 
		  {
            _internalAuditActivityRepository = internalAuditActivityRepository;
			_internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
			_internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
			_internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditScheduleRepository = internalAuditScheduleRepository;
			_internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
			_internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
			_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
			_userRepository = userRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;

        }

		 public async Task<PagedResultDto<GetInternalAuditActivityForViewDto>> GetAll(GetAllInternalAuditActivitiesInput input)
         {
			
			var filteredInternalAuditActivities = _internalAuditActivityRepository.GetAll()
						//.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						//.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
						//.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
						//.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
						//.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
						//.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
					//	.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.InternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId == input.InternalAuditPlanIdFilter);

			var pagedAndFilteredInternalAuditActivities = filteredInternalAuditActivities
                .OrderBy(input.Sorting ?? "id asc").ThenBy("StartTime")
                .PageBy(input);

			var internalAuditActivities = from o in pagedAndFilteredInternalAuditActivities
										  //join o2 in _lookup_organizationUnitRepository.GetAll() on (long)o.Department equals o2.Id into j2
										  //from s2 in j2.DefaultIfEmpty()

										  let Auditor = (from u in _userRepository.GetAll()
														 join o1 in _internalAuditActivityAuditTeamRepository.GetAll() on u.Id equals o1.AuditTeamId
														 where o1.InternalAuditActivityId == o.Id
														 select u.FullName).ToList()


										  let Department = (from ou in _lookup_organizationUnitRepository.GetAll() 
										                    join o4 in _internalAuditActivityDepartmentRepository.GetAll() on ou.Id equals o4.OrganizationUnitId
                                                            where o4.InternalAuditActivityId == o.Id
                                                            select ou.DisplayName).ToList()


                                          select new GetInternalAuditActivityForViewDto() {
							InternalAuditActivity = new InternalAuditActivityDto
							{
                                StartTime = o.StartTime,
                                EndTime = o.EndTime,
                                Description = o.Description,
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                Id = o.Id,
								DayDate=o.DayDate,
								Department=o.Department
								
							},
				             OrganizationUnit = string.Join(", ", Department),

							 Auditors = string.Join(", ", Auditor),

										  };
            internalAuditActivities = internalAuditActivities
                          .OrderBy(x => x.InternalAuditActivity.DayDate)
                          .ThenBy(x => x.InternalAuditActivity.StartTime)
                          .ThenBy(x => x.InternalAuditActivity.EndTime);
            var totalCount = await filteredInternalAuditActivities.CountAsync();

            return new PagedResultDto<GetInternalAuditActivityForViewDto>(
                totalCount,
                await internalAuditActivities.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditActivityForViewDto> GetInternalAuditActivityForView(int id)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.GetAsync(id);

            var output = new GetInternalAuditActivityForViewDto { InternalAuditActivity = ObjectMapper.Map<InternalAuditActivityDto>(internalAuditActivity) };
			
            return output;
         }
		 
		 public async Task<GetInternalAuditActivityForEditOutput> GetInternalAuditActivityForEdit(EntityDto input)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditActivityForEditOutput {InternalAuditActivity = ObjectMapper.Map<CreateOrEditInternalAuditActivityDto>(internalAuditActivity)};
			
            return output;
         }

		public async Task<object> CreateOrEdit(CreateOrEditInternalAuditActivityDto input)
		{
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			if (input.Id == null)
			{
				var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
				internalAuditSchedule.Status = 2;
				await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule);
			}

			input.StartTime = DateTime.ParseExact(input.StartT, "HH:mm", CultureInfo.InvariantCulture).TimeOfDay;
			input.EndTime = DateTime.ParseExact(input.EndT, "HH:mm", CultureInfo.InvariantCulture).TimeOfDay;

			var internalAuditActivity = ObjectMapper.Map<InternalAuditActivity>(input);


			if (AbpSession.TenantId != null)
			{
				internalAuditActivity.TenantId = (int?)AbpSession.TenantId;
			}
			//if (input.MemberedOrganizationUnit != null)
			//    internalAuditActivity.Departments = string.Join(",", input.MemberedOrganizationUnit);
			var Id = await _internalAuditActivityRepository.InsertOrUpdateAndGetIdAsync(internalAuditActivity);

			if (input.isFinished != null && input.isFinished.Value == true)
			{
				var activity = (from a in _internalAuditActivityRepository.GetAll()
								where a.DayDate == input.DayDate
								select a).ToList().LastOrDefault();
				//foreach(var itm in activity)
				//            {
				var AuditActivity = await _internalAuditActivityRepository.FirstOrDefaultAsync((int)activity.Id);
				AuditActivity.IsFinished = true;
				await _internalAuditActivityRepository.InsertOrUpdateAsync(AuditActivity);
				//}

				// This is commented by asim in 11/11/2021 beacuse it is now handle by a send notification button

				////var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(input.InternalAuditPlanId);
				////int diff = (internalAuditPlan.EndDate.Date - internalAuditPlan.StartDate.Date).Days;
				////diff= diff + 1;
				////var activities = (from a in await _internalAuditActivityRepository.GetAllListAsync()
				////				  where a.InternalAuditPlanId == input.InternalAuditPlanId
				////				  select a).ToList();
				////var group = activities.GroupBy(c => new { c.DayDate, c.IsFinished }).Select(group => new
				////{
				////	Date = group.Key.DayDate,
				////	IsFinish = group.Key.IsFinished,
				////	Count = group.Count()
				////});
				////if( diff==group.Count())
				////            {
				////	var internalAuditSchedule1 = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
				////	internalAuditSchedule1.Status = 3;

				////	await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule1);
				////	var auditor = (from ia in _internalAuditPlanAuditorRepository.GetAll()
				////				   where ia.InternalAuditPlanId == input.InternalAuditPlanId
				////				   select ia.AuditorId).ToList();
				////	var auditteam = (from ia in _internalAuditPlanAuditTeamRepository.GetAll()
				////				   where ia.InternalAuditPlanId == input.InternalAuditPlanId
				////				   select ia.AuditTeamId).ToList();
				////	foreach (var itm1 in auditor)
				////	{
				////		var user = await UserManager.GetUserByIdAsync(itm1);
				////		//await _userEmailer.(
				////		await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

				////	}
				////	foreach (var itm2 in auditteam)
				////	{
				////		var user = await UserManager.GetUserByIdAsync(itm2);
				////		//await _userEmailer.(
				////		await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

				////	}
				//	}
			}


			// Handle Activity Auditors - with null check
			if (input.MemberedActivityAuditor != null && input.MemberedActivityAuditor.Count > 0)
			{
				await _internalAuditActivityAuditorRepository.DeleteAsync(c => c.InternalAuditActivityId == Id);

                foreach (var item in input.MemberedActivityAuditor)
				{
					var InternalAuditPlanActivityAuditor = new InternalAuditActivityAuditor();
					InternalAuditPlanActivityAuditor.InternalAuditActivityId = Id;
					InternalAuditPlanActivityAuditor.AuditorId = item;
                    if (AbpSession.TenantId != null)
                    {
                        InternalAuditPlanActivityAuditor.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditActivityAuditorRepository.InsertAsync(InternalAuditPlanActivityAuditor);
				}
			}

			// Handle Audit Team - with null check
			if (input.MemberedActivityAuditTeam != null && input.MemberedActivityAuditTeam.Count > 0)
			{
                await _internalAuditActivityAuditTeamRepository.DeleteAsync(c => c.InternalAuditActivityId == Id);

                foreach (var item in input.MemberedActivityAuditTeam)
				{
					var InternalAuditPlanActivityAuditTeam = new InternalAuditActivityAuditTeam();
					InternalAuditPlanActivityAuditTeam.InternalAuditActivityId = Id;
					InternalAuditPlanActivityAuditTeam.AuditTeamId = item;
                    if (AbpSession.TenantId != null)
                    {
                        InternalAuditPlanActivityAuditTeam.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditActivityAuditTeamRepository.InsertAsync(InternalAuditPlanActivityAuditTeam);
				}
			}

			// Handle Departments/Auditees - with null check
            if (input.MemberedOrganizationUnit != null && input.MemberedOrganizationUnit.Count > 0)
            {
                await _internalAuditActivityDepartmentRepository.DeleteAsync(c => c.InternalAuditActivityId == Id);

                foreach (var item in input.MemberedOrganizationUnit)
				{
					var InternalAuditActivityDepartment = new InternalAuditActivityDepartment();
					InternalAuditActivityDepartment.InternalAuditActivityId = Id;
					InternalAuditActivityDepartment.OrganizationUnitId = item;
                    if (AbpSession.TenantId != null)
                    {
                        InternalAuditActivityDepartment.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditActivityDepartmentRepository.InsertAsync(InternalAuditActivityDepartment);
				}
			}
         //   }
   //         else
			//{

			//	var InternalAuditPlanAuditors = (from a in _internalAuditActivityAuditorRepository.GetAll()
			//									 join i in _internalAuditActivityRepository.GetAll() on a.InternalAuditActivityId equals i.Id
			//									 where a.InternalAuditActivityId == input.Id
			//									 select a).ToList();
			//	foreach (var item in InternalAuditPlanAuditors)
			//	{
			//		_internalAuditActivityAuditorRepository.Delete(item);

			//	}
			//	var InternalAuditPlanAuditTeams = (from a in _internalAuditActivityAuditTeamRepository.GetAll()
			//									   join i in _internalAuditActivityRepository.GetAll() on a.InternalAuditActivityId equals i.Id
			//									   where a.InternalAuditActivityId == input.Id
			//									   select a).ToList();
			//	foreach (var item in InternalAuditPlanAuditTeams)
			//	{
			//		_internalAuditActivityAuditTeamRepository.Delete(item);
			//	}
			//	foreach (var item in input.MemberedActivityAuditor)
			//	{
			//		var InternalAuditPlanAuditor = new InternalAuditActivityAuditor();
			//		InternalAuditPlanAuditor.InternalAuditActivityId = Id;
			//		InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);

			//		await _internalAuditActivityAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
			//	}
			//	foreach (var item in input.MemberedActivityAuditTeam)
			//	{
			//		var InternalAuditPlanAuditTeam = new InternalAuditActivityAuditTeam();
			//		InternalAuditPlanAuditTeam.InternalAuditActivityId = Id;
			//		InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt64(item);

			//		await _internalAuditActivityAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
			//	}
			//}
			return Id;
		}

		 protected virtual async Task Create(CreateOrEditInternalAuditActivityDto input)
         {
            var internalAuditActivity = ObjectMapper.Map<InternalAuditActivity>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditActivity.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditActivityRepository.InsertOrUpdateAndGetIdAsync(internalAuditActivity);
         }

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });

        }
		protected virtual async Task Update(CreateOrEditInternalAuditActivityDto input)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditActivity);
         }

         public async Task Delete(EntityDto input)
         {
            await _internalAuditActivityRepository.DeleteAsync(input.Id);
         }

		public async Task DeleteActivities(EntityDto input)
		{
			//var activies = (from ap in _internalAuditPlanRepository.GetAll()
			//				join aa in _internalAuditActivityRepository.GetAll() on ap.Id equals aa.InternalAuditPlanId
			//				where ap.Id == input.Id
			//				select aa).ToList();
			//foreach (var itm in activies)
			//{
				await _internalAuditActivityRepository.DeleteAsync(c=>c.InternalAuditPlanId== input.Id);
		//	}
		}

		public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown(int? id)
		{
			//(from o in _internalAuditScheduleDepartmentsRepository.GetAll()
			// where o.InternalAuditScheduleId == id
			// select o.OrganizationUnitId).ToList();
			return from o in  await _internalAuditScheduleDepartmentsRepository.GetAllListAsync()
				 join  ou in await _lookup_organizationUnitRepository.GetAllListAsync() on o.OrganizationUnitId equals ou.Id
				 where o.InternalAuditScheduleId == id.Value
				 select  new SelectListItem
                 {
                     Value = ou.Id.ToString(),
                     Text = ou.DisplayName 
                 };
        }
	}
}