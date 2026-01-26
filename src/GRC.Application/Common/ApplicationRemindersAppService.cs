using GRC.LookUps;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using GRC.MRM.Dtos;
using Abp.BackgroundJobs;

namespace GRC.Common
{
    public class ApplicationRemindersAppService : GRCAppServiceBase, IApplicationRemindersAppService
    {
		 private readonly IRepository<ApplicationReminder> _applicationReminderRepository;
		 private readonly IApplicationRemindersExcelExporter _applicationRemindersExcelExporter;
		 private readonly IRepository<TblTeam,int> _lookup_tblTeamRepository;
		 private readonly IStoreProcedureRepository _storeProcedureRepository;
		 private readonly IBackgroundJobManager _backgroundJobManager;


		  public ApplicationRemindersAppService(
			  IRepository<ApplicationReminder> applicationReminderRepository,
			  IApplicationRemindersExcelExporter applicationRemindersExcelExporter,
			  IRepository<TblTeam, int> lookup_tblTeamRepository,
			  IStoreProcedureRepository storeProcedureRepository,
			  IBackgroundJobManager backgroundJobManager)
		  {
			_applicationReminderRepository = applicationReminderRepository;
			_applicationRemindersExcelExporter = applicationRemindersExcelExporter;
			_lookup_tblTeamRepository = lookup_tblTeamRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_backgroundJobManager = backgroundJobManager;

		  }

		 public async Task<PagedResultDto<GetApplicationReminderForViewDto>> GetAll(GetAllApplicationRemindersInput input)
         {
			
			var filteredApplicationReminders = _applicationReminderRepository.GetAll()
						.Include( e => e.TblTeamFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Message.Contains(input.Filter) || e.Email.Contains(input.Filter))
						.WhereIf(input.MinReminderDateFilter != null, e => e.ReminderDate >= input.MinReminderDateFilter)
						.WhereIf(input.MaxReminderDateFilter != null, e => e.ReminderDate <= input.MaxReminderDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MessageFilter),  e => e.Message == input.MessageFilter)
						.WhereIf(input.MinIsSingleFilter != null, e => e.IsSingle >= input.MinIsSingleFilter)
						.WhereIf(input.MaxIsSingleFilter != null, e => e.IsSingle <= input.MaxIsSingleFilter)
						.WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
						.WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmailFilter),  e => e.Email == input.EmailFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TblTeamFk != null && e.TblTeamFk.TeamName == input.TblTeamTeamNameFilter);

			var pagedAndFilteredApplicationReminders = filteredApplicationReminders
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var applicationReminders = from o in pagedAndFilteredApplicationReminders
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetApplicationReminderForViewDto() {
							ApplicationReminder = new ApplicationReminderDto
							{
                                ReminderDate = o.ReminderDate,
                                Message = o.Message,
                                IsSingle = o.IsSingle,
                                RecordId = o.RecordId,
                                ModuleId = o.ModuleId,
                                Email = o.Email,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString()
						};

            var totalCount = await filteredApplicationReminders.CountAsync();

            return new PagedResultDto<GetApplicationReminderForViewDto>(
                totalCount,
                await applicationReminders.ToListAsync()
            );
         }
		 
		 public async Task<GetApplicationReminderForViewDto> GetApplicationReminderForView(int id)
         {
            var applicationReminder = await _applicationReminderRepository.GetAsync(id);

            var output = new GetApplicationReminderForViewDto { ApplicationReminder = ObjectMapper.Map<ApplicationReminderDto>(applicationReminder) };

		    if (output.ApplicationReminder.TblTeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.ApplicationReminder.TblTeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }
			
            return output;
         }
		 
		 public async Task<GetApplicationReminderForEditOutput> GetApplicationReminderForEdit(EntityDto input)
         {
            var applicationReminder = await _applicationReminderRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetApplicationReminderForEditOutput {ApplicationReminder = ObjectMapper.Map<CreateOrEditApplicationReminderDto>(applicationReminder)};

		    if (output.ApplicationReminder.TblTeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.ApplicationReminder.TblTeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditApplicationReminderDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditApplicationReminderDto input)
         {
            var applicationReminder = ObjectMapper.Map<ApplicationReminder>(input);


			if (AbpSession.TenantId != null)
			{
				applicationReminder.TenantId = (int?) AbpSession.TenantId;
			}


            var reminderId = await _applicationReminderRepository.InsertAndGetIdAsync(applicationReminder);

			// Schedule background job to send notification
			await ScheduleReminderNotification(reminderId, input);
         }

		 /// <summary>
		 /// Schedule background job to send reminder notification at the specified date/time
		 /// </summary>
		 private async Task ScheduleReminderNotification(int reminderId, CreateOrEditApplicationReminderDto input)
		 {
			var jobArgs = new ApplicationReminderNotificationJobArgs
			{
				TenantId = AbpSession.TenantId,
				ReminderId = reminderId,
				UserId = input.UserId,
				TeamId = input.TblTeamId,
				ExternalEmail = input.Email,
				Message = input.Message,
				ReminderDate = input.ReminderDate,
				RecordId = input.RecordId,
				ModuleId = input.ModuleId,
				IsSingle = input.IsSingle,
				SenderId = AbpSession.UserId
			};

			// Calculate delay until reminder date
			var delay = input.ReminderDate - DateTime.Now;

			if (delay.TotalSeconds > 0)
			{
				// Schedule job to run at reminder date
				await _backgroundJobManager.EnqueueAsync<ApplicationReminderNotificationJob, ApplicationReminderNotificationJobArgs>(
					jobArgs,
					BackgroundJobPriority.Normal,
					delay
				);
			}
			else
			{
				// If reminder date is in the past or now, send immediately
				await _backgroundJobManager.EnqueueAsync<ApplicationReminderNotificationJob, ApplicationReminderNotificationJobArgs>(
					jobArgs
				);
			}
		 }

		 protected virtual async Task Update(CreateOrEditApplicationReminderDto input)
         {
            var applicationReminder = await _applicationReminderRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, applicationReminder);
         }

         public async Task Delete(EntityDto input)
         {
            await _applicationReminderRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetApplicationRemindersToExcel(GetAllApplicationRemindersForExcelInput input)
         {
			
			var filteredApplicationReminders = _applicationReminderRepository.GetAll()
						.Include( e => e.TblTeamFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Message.Contains(input.Filter) || e.Email.Contains(input.Filter))
						.WhereIf(input.MinReminderDateFilter != null, e => e.ReminderDate >= input.MinReminderDateFilter)
						.WhereIf(input.MaxReminderDateFilter != null, e => e.ReminderDate <= input.MaxReminderDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MessageFilter),  e => e.Message == input.MessageFilter)
						.WhereIf(input.MinIsSingleFilter != null, e => e.IsSingle >= input.MinIsSingleFilter)
						.WhereIf(input.MaxIsSingleFilter != null, e => e.IsSingle <= input.MaxIsSingleFilter)
						.WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
						.WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmailFilter),  e => e.Email == input.EmailFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TblTeamFk != null && e.TblTeamFk.TeamName == input.TblTeamTeamNameFilter);

			var query = (from o in filteredApplicationReminders
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetApplicationReminderForViewDto() { 
							ApplicationReminder = new ApplicationReminderDto
							{
                                ReminderDate = o.ReminderDate,
                                Message = o.Message,
                                IsSingle = o.IsSingle,
                                RecordId = o.RecordId,
                                ModuleId = o.ModuleId,
                                Email = o.Email,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString()
						 });


            var applicationReminderListDtos = await query.ToListAsync();

            return _applicationRemindersExcelExporter.ExportToFile(applicationReminderListDtos);
         }


			public async Task<List<ApplicationReminderTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown()
			{
				return await _lookup_tblTeamRepository.GetAll()
					.Select(tblTeam => new ApplicationReminderTblTeamLookupTableDto
					{
						Id = tblTeam.Id,
						DisplayName = tblTeam == null || tblTeam.TeamName == null ? "" : tblTeam.TeamName.ToString()
					}).ToListAsync();
			}

			/// <summary>
			/// Get reminders for a specific record in a module
			/// </summary>
			public async Task<List<ApplicationReminderDto>> GetRemindersByRecordId(int recordId, int moduleId)
			{
				var reminders = await _applicationReminderRepository.GetAll()
					.Where(r => r.RecordId == recordId && r.ModuleId == moduleId)
					.OrderByDescending(r => r.ReminderDate)
					.ToListAsync();

				return ObjectMapper.Map<List<ApplicationReminderDto>>(reminders);
			}

			/// <summary>
			/// Get users list with department hierarchy for dropdown
			/// </summary>
			public async Task<IEnumerable<Employee>> UserListWithDepartment()
			{
				var parameters = new SqlParameter[] {
					new SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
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

    }
}