using GRC.SalesVisitManager;
using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.SalesVisitManager
{
    public class SalesRemindersAppService : GRCAppServiceBase, ISalesRemindersAppService
    {
        private readonly IRepository<SalesReminder> _salesReminderRepository;
        private readonly IRepository<SalesVisit, int> _lookup_salesVisitRepository;
        private readonly IRepository<SalesCompany, int> _lookup_salesCompanyRepository;
        private readonly IRepository<SalesWeeklyPlan, int> _lookup_salesWeeklyPlanRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesTeam, int> _lookup_salesTeamRepository;

        public SalesRemindersAppService(IRepository<SalesReminder> salesReminderRepository, IRepository<SalesVisit, int> lookup_salesVisitRepository, IRepository<SalesCompany, int> lookup_salesCompanyRepository, IRepository<SalesWeeklyPlan, int> lookup_salesWeeklyPlanRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesTeam, int> lookup_salesTeamRepository)
        {
            _salesReminderRepository = salesReminderRepository;
            _lookup_salesVisitRepository = lookup_salesVisitRepository;
            _lookup_salesCompanyRepository = lookup_salesCompanyRepository;
            _lookup_salesWeeklyPlanRepository = lookup_salesWeeklyPlanRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_salesTeamRepository = lookup_salesTeamRepository;

        }

        public async Task<PagedResultDto<GetSalesReminderForViewDto>> GetAll(GetAllSalesRemindersInput input)
        {

            var filteredSalesReminders = _salesReminderRepository.GetAll()
                        .Include(e => e.SalesVisitFk)
                        .Include(e => e.SalesCompanyFk)
                        .Include(e => e.SalesWeeklyPlanFk)
                        .Include(e => e.UserFk)
                        .Include(e => e.SalesTeamFk)
                        .Include(e => e.CompletedByUserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Message.Contains(input.Filter) || e.Email.Contains(input.Filter))
                        .WhereIf(input.MinReminderTypeFilter != null, e => e.ReminderType >= input.MinReminderTypeFilter)
                        .WhereIf(input.MaxReminderTypeFilter != null, e => e.ReminderType <= input.MaxReminderTypeFilter)
                        .WhereIf(input.MinReminderDateFilter != null, e => e.ReminderDate >= input.MinReminderDateFilter)
                        .WhereIf(input.MaxReminderDateFilter != null, e => e.ReminderDate <= input.MaxReminderDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MessageFilter), e => e.Message == input.MessageFilter)
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
                        .WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
                        .WhereIf(input.MinIsSingleFilter != null, e => e.IsSingle >= input.MinIsSingleFilter)
                        .WhereIf(input.MaxIsSingleFilter != null, e => e.IsSingle <= input.MaxIsSingleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EmailFilter), e => e.Email == input.EmailFilter)
                        .WhereIf(input.MinRecurrenceTypeFilter != null, e => e.RecurrenceType >= input.MinRecurrenceTypeFilter)
                        .WhereIf(input.MaxRecurrenceTypeFilter != null, e => e.RecurrenceType <= input.MaxRecurrenceTypeFilter)
                        .WhereIf(input.MinRecurrenceEndDateFilter != null, e => e.RecurrenceEndDate >= input.MinRecurrenceEndDateFilter)
                        .WhereIf(input.MaxRecurrenceEndDateFilter != null, e => e.RecurrenceEndDate <= input.MaxRecurrenceEndDateFilter)
                        .WhereIf(input.MinSnoozedUntilFilter != null, e => e.SnoozedUntil >= input.MinSnoozedUntilFilter)
                        .WhereIf(input.MaxSnoozedUntilFilter != null, e => e.SnoozedUntil <= input.MaxSnoozedUntilFilter)
                        .WhereIf(input.MinCompletedDateFilter != null, e => e.CompletedDate >= input.MinCompletedDateFilter)
                        .WhereIf(input.MaxCompletedDateFilter != null, e => e.CompletedDate <= input.MaxCompletedDateFilter)
                        .WhereIf(input.SalesVisitIdFilter.HasValue, e => e.SalesVisitId == input.SalesVisitIdFilter.Value)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesVisitNotesFilter), e => e.SalesVisitFk != null && e.SalesVisitFk.Notes == input.SalesVisitNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesCompanyNameFilter), e => e.SalesCompanyFk != null && e.SalesCompanyFk.Name == input.SalesCompanyNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesWeeklyPlanPlanNameFilter), e => e.SalesWeeklyPlanFk != null && e.SalesWeeklyPlanFk.PlanName == input.SalesWeeklyPlanPlanNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesTeamNameFilter), e => e.SalesTeamFk != null && e.SalesTeamFk.Name == input.SalesTeamNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.CompletedByUserFk != null && e.CompletedByUserFk.Name == input.UserName2Filter);

            var pagedAndFilteredSalesReminders = filteredSalesReminders
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesReminders = from o in pagedAndFilteredSalesReminders
                                 join o1 in _lookup_salesVisitRepository.GetAll() on o.SalesVisitId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 join o2 in _lookup_salesCompanyRepository.GetAll() on o.SalesCompanyId equals o2.Id into j2
                                 from s2 in j2.DefaultIfEmpty()

                                 join o3 in _lookup_salesWeeklyPlanRepository.GetAll() on o.SalesWeeklyPlanId equals o3.Id into j3
                                 from s3 in j3.DefaultIfEmpty()

                                 join o4 in _lookup_userRepository.GetAll() on o.UserId equals o4.Id into j4
                                 from s4 in j4.DefaultIfEmpty()

                                 join o5 in _lookup_salesTeamRepository.GetAll() on o.SalesTeamId equals o5.Id into j5
                                 from s5 in j5.DefaultIfEmpty()

                                 join o6 in _lookup_userRepository.GetAll() on o.CompletedByUserId equals o6.Id into j6
                                 from s6 in j6.DefaultIfEmpty()

                                 select new
                                 {

                                     o.ReminderType,
                                     o.ReminderDate,
                                     o.Message,
                                     o.Status,
                                     o.Priority,
                                     o.IsSingle,
                                     o.Email,
                                     o.RecurrenceType,
                                     o.RecurrenceEndDate,
                                     o.SnoozedUntil,
                                     o.CompletedDate,
                                     Id = o.Id,
                                     SalesVisitNotes = s1 == null || s1.Notes == null ? "" : s1.Notes.ToString(),
                                     SalesCompanyName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                     SalesWeeklyPlanPlanName = s3 == null || s3.PlanName == null ? "" : s3.PlanName.ToString(),
                                     UserName = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                                     SalesTeamName = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                                     UserName2 = s6 == null || s6.Name == null ? "" : s6.Name.ToString()
                                 };

            var totalCount = await filteredSalesReminders.CountAsync();

            var dbList = await salesReminders.ToListAsync();
            var results = new List<GetSalesReminderForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesReminderForViewDto()
                {
                    SalesReminder = new SalesReminderDto
                    {

                        ReminderType = o.ReminderType,
                        ReminderDate = o.ReminderDate,
                        Message = o.Message,
                        Status = o.Status,
                        Priority = o.Priority,
                        IsSingle = o.IsSingle,
                        Email = o.Email,
                        RecurrenceType = o.RecurrenceType,
                        RecurrenceEndDate = o.RecurrenceEndDate,
                        SnoozedUntil = o.SnoozedUntil,
                        CompletedDate = o.CompletedDate,
                        Id = o.Id,
                    },
                    SalesVisitNotes = o.SalesVisitNotes,
                    SalesCompanyName = o.SalesCompanyName,
                    SalesWeeklyPlanPlanName = o.SalesWeeklyPlanPlanName,
                    UserName = o.UserName,
                    SalesTeamName = o.SalesTeamName,
                    UserName2 = o.UserName2
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesReminderForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSalesReminderForEditOutput> GetSalesReminderForEdit(EntityDto input)
        {
            var salesReminder = await _salesReminderRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesReminderForEditOutput { SalesReminder = ObjectMapper.Map<CreateOrEditSalesReminderDto>(salesReminder) };

            if (output.SalesReminder.SalesVisitId != null)
            {
                var _lookupSalesVisit = await _lookup_salesVisitRepository.FirstOrDefaultAsync((int)output.SalesReminder.SalesVisitId);
                output.SalesVisitNotes = _lookupSalesVisit?.Notes?.ToString();
            }

            if (output.SalesReminder.SalesCompanyId != null)
            {
                var _lookupSalesCompany = await _lookup_salesCompanyRepository.FirstOrDefaultAsync((int)output.SalesReminder.SalesCompanyId);
                output.SalesCompanyName = _lookupSalesCompany?.Name?.ToString();
            }

            if (output.SalesReminder.SalesWeeklyPlanId != null)
            {
                var _lookupSalesWeeklyPlan = await _lookup_salesWeeklyPlanRepository.FirstOrDefaultAsync((int)output.SalesReminder.SalesWeeklyPlanId);
                output.SalesWeeklyPlanPlanName = _lookupSalesWeeklyPlan?.PlanName?.ToString();
            }

            if (output.SalesReminder.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesReminder.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.SalesReminder.SalesTeamId != null)
            {
                var _lookupSalesTeam = await _lookup_salesTeamRepository.FirstOrDefaultAsync((int)output.SalesReminder.SalesTeamId);
                output.SalesTeamName = _lookupSalesTeam?.Name?.ToString();
            }

            if (output.SalesReminder.CompletedByUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesReminder.CompletedByUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesReminderDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        protected virtual async Task Create(CreateOrEditSalesReminderDto input)
        {
            var salesReminder = ObjectMapper.Map<SalesReminder>(input);

            if (AbpSession.TenantId != null)
            {
                salesReminder.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesReminderRepository.InsertAsync(salesReminder);

        }

        protected virtual async Task Update(CreateOrEditSalesReminderDto input)
        {
            var salesReminder = await _salesReminderRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesReminder);

        }

        public async Task Delete(EntityDto input)
        {
            await _salesReminderRepository.DeleteAsync(input.Id);
        }

        public async Task<List<SalesReminderSummaryDto>> GetRemindersByVisitId(int salesVisitId)
        {
            var reminders = await _salesReminderRepository.GetAll()
                .Where(r => r.SalesVisitId == salesVisitId)
                .OrderByDescending(r => r.ReminderDate)
                .Select(r => new SalesReminderSummaryDto
                {
                    Id = r.Id,
                    ReminderType = r.ReminderType,
                    ReminderDate = r.ReminderDate,
                    Message = r.Message,
                    Priority = r.Priority,
                    Status = r.Status
                })
                .ToListAsync();
            return reminders;
        }

        public async Task<List<SalesReminderSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown()
        {
            return await _lookup_salesVisitRepository.GetAll()
                .Select(salesVisit => new SalesReminderSalesVisitLookupTableDto
                {
                    Id = salesVisit.Id,
                    DisplayName = salesVisit == null || salesVisit.Notes == null ? "" : salesVisit.Notes.ToString()
                }).ToListAsync();
        }

        public async Task<List<SalesReminderSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown()
        {
            return await _lookup_salesCompanyRepository.GetAll()
                .Select(salesCompany => new SalesReminderSalesCompanyLookupTableDto
                {
                    Id = salesCompany.Id,
                    DisplayName = salesCompany == null || salesCompany.Name == null ? "" : salesCompany.Name.ToString()
                }).ToListAsync();
        }

        public async Task<List<SalesReminderSalesWeeklyPlanLookupTableDto>> GetAllSalesWeeklyPlanForTableDropdown()
        {
            return await _lookup_salesWeeklyPlanRepository.GetAll()
                .Select(salesWeeklyPlan => new SalesReminderSalesWeeklyPlanLookupTableDto
                {
                    Id = salesWeeklyPlan.Id,
                    DisplayName = salesWeeklyPlan == null || salesWeeklyPlan.PlanName == null ? "" : salesWeeklyPlan.PlanName.ToString()
                }).ToListAsync();
        }

        public async Task<List<SalesReminderUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesReminderUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        public async Task<List<SalesReminderSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown()
        {
            return await _lookup_salesTeamRepository.GetAll()
                .Select(salesTeam => new SalesReminderSalesTeamLookupTableDto
                {
                    Id = salesTeam.Id,
                    DisplayName = salesTeam == null || salesTeam.Name == null ? "" : salesTeam.Name.ToString()
                }).ToListAsync();
        }

    }
}