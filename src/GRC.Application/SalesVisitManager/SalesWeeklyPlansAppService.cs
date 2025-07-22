using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public class SalesWeeklyPlansAppService : GRCAppServiceBase, ISalesWeeklyPlansAppService
    {
        private readonly IRepository<SalesWeeklyPlan> _salesWeeklyPlanRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;
        private readonly IRepository<SalesTarget> _salesTargetRepository;

        public SalesWeeklyPlansAppService(
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesCompanyType> salesCompanyTypeRepository,
            IRepository<SalesTarget> salesTargetRepository)
        {
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _salesTargetRepository = salesTargetRepository;
        }

        public async Task<PagedResultDto<SalesWeeklyPlanDto>> GetSalesWeeklyPlans(PagedAndSortedResultRequestDto input)
        {
            var query = from plan in _salesWeeklyPlanRepository.GetAll()
                        .Include(p => p.User)
                        .Include(p => p.SalesWeeklyPlanItems)
                        select new SalesWeeklyPlanDto
                        {
                            Id = plan.Id,
                            WeekStartDate = plan.WeekStartDate,
                            WeekEndDate = plan.WeekEndDate,
                            UserId = plan.UserId,
                            UserName = plan.User.FullName,
                            DailyVisitTarget = plan.DailyVisitTarget,
                            NewVisitRatio = plan.NewVisitRatio,
                            OptimizeRoute = plan.OptimizeRoute,
                            TotalPlannedVisits = plan.SalesWeeklyPlanItems.Count,
                            CompletedVisits = plan.SalesWeeklyPlanItems.Count(i => i.IsCompleted),
                            CompletionPercentage = plan.SalesWeeklyPlanItems.Any() ? 
                                plan.SalesWeeklyPlanItems.Count(i => i.IsCompleted) * 100 / plan.SalesWeeklyPlanItems.Count : 0,
                            Status = plan.Status,
                            Notes = plan.Notes,
                            CreationTime = plan.CreationTime
                        };

            var totalCount = await query.CountAsync();

            var plans = await query
                .OrderBy(input.Sorting ?? "WeekStartDate desc")
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<SalesWeeklyPlanDto>(totalCount, plans);
        }

        public async Task<SalesWeeklyPlanDto> GetSalesWeeklyPlan(int id)
        {
            var plan = await _salesWeeklyPlanRepository.GetAll()
                .Include(p => p.User)
                .Include(p => p.SalesWeeklyPlanItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
            {
                throw new Abp.UI.UserFriendlyException("Weekly plan not found");
            }

            return new SalesWeeklyPlanDto
            {
                Id = plan.Id,
                WeekStartDate = plan.WeekStartDate,
                WeekEndDate = plan.WeekEndDate,
                UserId = plan.UserId,
                UserName = plan.User?.FullName,
                DailyVisitTarget = plan.DailyVisitTarget,
                NewVisitRatio = plan.NewVisitRatio,
                OptimizeRoute = plan.OptimizeRoute,
                TotalPlannedVisits = plan.SalesWeeklyPlanItems?.Count ?? 0,
                CompletedVisits = plan.SalesWeeklyPlanItems?.Count(i => i.IsCompleted) ?? 0,
                CompletionPercentage = plan.SalesWeeklyPlanItems?.Any() == true ? 
                    plan.SalesWeeklyPlanItems.Count(i => i.IsCompleted) * 100 / plan.SalesWeeklyPlanItems.Count : 0,
                Status = plan.Status,
                Notes = plan.Notes,
                CreationTime = plan.CreationTime
            };
        }

        public async Task<SalesWeeklyPlanDto> CreateSalesWeeklyPlan(SalesWeeklyPlanDto input)
        {
            var plan = new SalesWeeklyPlan
            {
                WeekStartDate = input.WeekStartDate,
                WeekEndDate = input.WeekEndDate,
                UserId = input.UserId,
                DailyVisitTarget = input.DailyVisitTarget,
                NewVisitRatio = input.NewVisitRatio,
                OptimizeRoute = input.OptimizeRoute,
                Status = input.Status,
                Notes = input.Notes
            };

            var createdPlan = await _salesWeeklyPlanRepository.InsertAsync(plan);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesWeeklyPlan(createdPlan.Id);
        }

        public async Task<SalesWeeklyPlanDto> UpdateSalesWeeklyPlan(SalesWeeklyPlanDto input)
        {
            var plan = await _salesWeeklyPlanRepository.GetAsync(input.Id);
            
            plan.WeekStartDate = input.WeekStartDate;
            plan.WeekEndDate = input.WeekEndDate;
            plan.UserId = input.UserId;
            plan.DailyVisitTarget = input.DailyVisitTarget;
            plan.NewVisitRatio = input.NewVisitRatio;
            plan.OptimizeRoute = input.OptimizeRoute;
            plan.Status = input.Status;
            plan.Notes = input.Notes;

            await _salesWeeklyPlanRepository.UpdateAsync(plan);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesWeeklyPlan(input.Id);
        }

        public async Task DeleteSalesWeeklyPlan(int id)
        {
            await _salesWeeklyPlanRepository.DeleteAsync(id);
        }

        public async Task<SalesWeeklyPlanDto> GenerateWeeklyPlan(GenerateWeeklyPlanInput input)
        {
            // Calculate week end date
            var weekEndDate = input.WeekStartDate.AddDays(6);

            // Get companies based on filters
            var companiesQuery = _salesCompanyRepository.GetAll().Where(c => c.IsActive);

            if (input.AreaIds != null && input.AreaIds.Any())
            {
                companiesQuery = companiesQuery.Where(c => input.AreaIds.Contains(c.SalesAreaId.GetValueOrDefault()));
            }

            if (input.CompanyTypeIds != null && input.CompanyTypeIds.Any())
            {
                companiesQuery = companiesQuery.Where(c => input.CompanyTypeIds.Contains(c.SalesCompanyTypeId.GetValueOrDefault()));
            }

            var companies = await companiesQuery.ToListAsync();
            
            // Calculate total planned visits for the week
            var totalPlannedVisits = input.DailyVisitTarget * 5; // Monday to Friday

            // Create the weekly plan
            var plan = new SalesWeeklyPlan
            {
                WeekStartDate = input.WeekStartDate,
                WeekEndDate = weekEndDate,
                UserId = (long)AbpSession.UserId, // Use current logged-in user
                DailyVisitTarget = input.DailyVisitTarget,
                NewVisitRatio = input.NewVisitRatio,
                OptimizeRoute = input.OptimizeRoute,
                Status = "Draft",
                Notes = $"Generated plan with {input.DailyVisitTarget} daily visits target. " +
                       $"New visit ratio: {input.NewVisitRatio}%. " +
                       $"Route optimization: {(input.OptimizeRoute ? "Enabled" : "Disabled")}."
            };

            var createdPlan = await _salesWeeklyPlanRepository.InsertAsync(plan);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesWeeklyPlan(createdPlan.Id);
        }

        public async Task<SalesWeeklyPlanDto> GetCurrentWeekPlan()
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1); // Monday

            var currentWeekPlan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(p => 
                p.WeekStartDate <= startOfWeek && p.WeekEndDate >= startOfWeek);

            if (currentWeekPlan == null)
            {
                // Create a default current week plan based on user targets
                var weekEndDate = startOfWeek.AddDays(6);
                var currentUserId = AbpSession.UserId;
                
                // Get user's current monthly target to calculate daily target
                var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var userTarget = await _salesTargetRepository.GetAll()
                    .FirstOrDefaultAsync(t => t.UserId == currentUserId && t.Period == currentMonth);
                
                // Calculate daily visit target from monthly target (assuming 20 working days per month)
                var dailyVisitTarget = userTarget?.VisitTarget > 0 ? userTarget.VisitTarget / 20 : 3;
                
                // Calculate new visit ratio based on historical performance or default to 60%
                var newVisitRatio = 60; // Could be calculated from historical data
                
                currentWeekPlan = new SalesWeeklyPlan
                {
                    WeekStartDate = startOfWeek,
                    WeekEndDate = weekEndDate,
                    UserId = (long)currentUserId,
                    DailyVisitTarget = dailyVisitTarget,
                    NewVisitRatio = newVisitRatio,
                    OptimizeRoute = true, // Default to optimized routing
                    Status = "Active",
                    Notes = $"Auto-generated current week plan (Daily target: {dailyVisitTarget} visits, New visit ratio: {newVisitRatio}%)"
                };

                currentWeekPlan = await _salesWeeklyPlanRepository.InsertAsync(currentWeekPlan);
                await CurrentUnitOfWork.SaveChangesAsync();
            }

            return await GetSalesWeeklyPlan(currentWeekPlan.Id);
        }
    }
}