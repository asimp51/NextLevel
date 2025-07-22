using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dto;
using Abp.Linq.Extensions;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    public class SalesDashboardAppService : GRCAppServiceBase, ISalesDashboardAppService
    {
        private readonly IRepository<SalesVisit> _salesVisitRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<SalesVisitService> _salesVisitServiceRepository;
        private readonly IRepository<SalesService> _salesServiceRepository;
        private readonly IRepository<SalesWeeklyPlan> _salesWeeklyPlanRepository;
        private readonly IRepository<SalesWeeklyPlanItem> _salesWeeklyPlanItemRepository;

        public SalesDashboardAppService(
            IRepository<SalesVisit> salesVisitRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<User, long> userRepository,
            IRepository<SalesVisitService> salesVisitServiceRepository,
            IRepository<SalesService> salesServiceRepository,
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository)
        {
            _salesVisitRepository = salesVisitRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _userRepository = userRepository;
            _salesVisitServiceRepository = salesVisitServiceRepository;
            _salesServiceRepository = salesServiceRepository;
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
        }

        public async Task<SalesDashboardDto> GetSalesDashboard(DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Default to current month if no dates provided
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                var now = DateTime.Now;
                fromDate = new DateTime(now.Year, now.Month, 1);
                toDate = fromDate.Value.AddMonths(1).AddDays(-1);
            }

            var visitsQuery = _salesVisitRepository.GetAll()
                .Where(v => v.VisitDate >= fromDate && v.VisitDate <= toDate);

            // Key Performance Indicators
            var totalVisits = await visitsQuery.CountAsync();
            var averageOutcome = totalVisits > 0 ? await visitsQuery.AverageAsync(v => (double?)v.Outcome) ?? 0 : 0;
            var uniqueCompanies = await visitsQuery.Select(v => v.SalesCompanyId).Distinct().CountAsync();
            var highInterestCompanies = await visitsQuery.Where(v => v.Outcome >= 80).Select(v => v.SalesCompanyId).Distinct().CountAsync();

            // Visits over time (daily breakdown)
            var visitsOverTime = await visitsQuery
                .GroupBy(v => v.VisitDate.Date)
                .Select(g => new VisitOverTimeDto
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            // Outcome distribution
            var outcomeDistribution = await visitsQuery
                .GroupBy(v => v.Outcome / 20 * 20) // Group by 20% ranges (0-20, 20-40, etc.)
                .Select(g => new OutcomeDistributionDto
                {
                    Range = $"{g.Key}-{g.Key + 20}%",
                    Count = g.Count()
                })
                .ToListAsync();


            // Recent visits with services
            var recentVisits = await (from visit in visitsQuery
                                     join company in _salesCompanyRepository.GetAll() on visit.SalesCompanyId equals company.Id into companyJoin
                                     from company in companyJoin.DefaultIfEmpty()
                                     join user in _userRepository.GetAll() on visit.UserId equals user.Id into userJoin
                                     from user in userJoin.DefaultIfEmpty()
                                     orderby visit.VisitDate descending
                                     select new
                                     {
                                         VisitId = visit.Id,
                                         VisitDate = visit.VisitDate,
                                         SalesUserName = user != null ? (user.Name + " " + user.Surname).Trim() : string.Empty,
                                         CompanyName = company != null ? company.Name ?? string.Empty : string.Empty,
                                         Outcome = visit.Outcome,
                                         VisitType = visit.VisitType ?? string.Empty,
                                         Notes = visit.Notes ?? string.Empty
                                     })
                                     .Take(10)
                                     .ToListAsync();

            // Get services for these visits
            var visitIds = recentVisits.Select(v => v.VisitId).ToList();
            var visitServices = await (from vs in _salesVisitServiceRepository.GetAll()
                                      join s in _salesServiceRepository.GetAll() on vs.SalesServiceId equals s.Id
                                      where visitIds.Contains(vs.SalesVisitId) && vs.IsDiscussed
                                      group s.Name by vs.SalesVisitId into g
                                      select new { VisitId = g.Key, Services = string.Join(", ", g) })
                                      .ToListAsync();

            // Combine the data
            var recentVisitDtos = recentVisits.Select(v => new RecentVisitDto
            {
                VisitDate = v.VisitDate,
                SalesUserName = v.SalesUserName,
                CompanyName = v.CompanyName,
                Outcome = v.Outcome,
                Services = visitServices.FirstOrDefault(vs => vs.VisitId == v.VisitId)?.Services ?? string.Empty,
                VisitType = v.VisitType,
                Notes = v.Notes
            }).ToList();

            // Performance by area
            var areaPerformance = await (from visit in visitsQuery
                                        join company in _salesCompanyRepository.GetAll() on visit.SalesCompanyId equals company.Id into companyJoin
                                        from company in companyJoin.DefaultIfEmpty()
                                        join area in _salesAreaRepository.GetAll() on company.SalesAreaId equals area.Id into areaJoin
                                        from area in areaJoin.DefaultIfEmpty()
                                        where area != null
                                        group new { visit, company } by new { area.Id, area.Name } into g
                                        select new AreaPerformanceDto
                                        {
                                            AreaId = g.Key.Id,
                                            AreaName = g.Key.Name ?? string.Empty,
                                            TotalVisits = g.Count(),
                                            LeadsGenerated = g.Where(x => x.visit.Outcome > 50).Count(),
                                            SuccessRate = g.Average(x => (double?)x.visit.Outcome) ?? 0,
                                            CompanyCount = g.Select(x => x.company != null ? x.company.Id : 0).Where(id => id != 0).Distinct().Count()
                                        }).ToListAsync();

            return new SalesDashboardDto
            {
                TotalVisits = totalVisits,
                AverageOutcome = (int)Math.Round(averageOutcome),
                UniqueCompanies = uniqueCompanies,
                HighInterestCompanies = highInterestCompanies,
                VisitsOverTime = visitsOverTime,
                OutcomeDistribution = outcomeDistribution,
                PerformanceByArea = areaPerformance,
                RecentVisits = recentVisitDtos
            };
        }

        public async Task<ManagerDashboardDto> GetManagerDashboard(int? teamId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Default to current month if no dates provided
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                var now = DateTime.Now;
                fromDate = new DateTime(now.Year, now.Month, 1);
                toDate = fromDate.Value.AddMonths(1).AddDays(-1);
            }

            var visitsQuery = _salesVisitRepository.GetAll()
                .Where(v => v.VisitDate >= fromDate && v.VisitDate <= toDate);

            // Filter by team if specified
            if (teamId.HasValue)
            {
                // Note: This would require joining with team members table
                // For now, we'll just return all data
            }

            // Team performance with actual calculations (optimized)
            var teamPerformance = await (from team in _salesTeamRepository.GetAll()
                                        join teamMember in _salesTeamMemberRepository.GetAll() on team.Id equals teamMember.SalesTeamId into teamMembers
                                        select new
                                        {
                                            Team = team,
                                            TeamMembers = teamMembers.Select(tm => tm.UserId).ToList()
                                        })
                                        .ToListAsync();

            var teamPerformanceDtos = new List<TeamPerformanceDto>();
            
            foreach (var teamData in teamPerformance)
            {
                // Get visits for this team's members
                var teamVisitsCount = await visitsQuery
                    .Where(v => teamData.TeamMembers.Contains(v.UserId))
                    .CountAsync();
                
                var teamLeadsCount = await visitsQuery
                    .Where(v => teamData.TeamMembers.Contains(v.UserId) && v.Outcome > 50)
                    .CountAsync();
                
                var teamSuccessRate = teamVisitsCount > 0 
                    ? await visitsQuery
                        .Where(v => teamData.TeamMembers.Contains(v.UserId))
                        .AverageAsync(v => (double?)v.Outcome) ?? 0
                    : 0;
                
                teamPerformanceDtos.Add(new TeamPerformanceDto
                {
                    TeamId = teamData.Team.Id,
                    TeamName = teamData.Team.Name ?? string.Empty,
                    TotalVisits = teamVisitsCount,
                    CompletedVisits = teamVisitsCount, // All visits in period are considered completed
                    LeadsGenerated = teamLeadsCount,
                    CompletionRate = teamVisitsCount > 0 ? 100.0 : 0.0, // All visits are completed
                    SuccessRate = teamSuccessRate,
                    MemberCount = teamData.TeamMembers.Count
                });
            }

            // User performance with calculated metrics
            var userPerformanceData = await (from visit in visitsQuery
                                            join user in _userRepository.GetAll() on visit.UserId equals user.Id
                                            join teamMember in _salesTeamMemberRepository.GetAll() on user.Id equals teamMember.UserId into teamJoin
                                            from teamMember in teamJoin.DefaultIfEmpty()
                                            join team in _salesTeamRepository.GetAll() on teamMember.SalesTeamId equals team.Id into teamNameJoin
                                            from team in teamNameJoin.DefaultIfEmpty()
                                            select new { visit, user, team, teamMember })
                                            .ToListAsync();

            var userPerformanceGroups = userPerformanceData
                .GroupBy(x => new { x.user.Id, x.user.Name, x.user.Surname, TeamName = x.team?.Name, UserId = x.user.Id })
                .ToList();

            var userPerformance = new List<UserPerformanceDto>();

            foreach (var userGroup in userPerformanceGroups)
            {
                var userVisits = userGroup.ToList();
                var totalVisits = userVisits.Count;
                var leadsGenerated = userVisits.Count(x => x.visit.Outcome > 50);
                var successRate = totalVisits > 0 ? userVisits.Average(x => (double)x.visit.Outcome) : 0;
                
                // Calculate completion rate based on planned visits for this user
                // Note: SalesWeeklyPlan now belongs to a User directly, so we use UserId from the plan
                var userPlannedVisits = await (from wp in _salesWeeklyPlanRepository.GetAll()
                                              join wpi in _salesWeeklyPlanItemRepository.GetAll() on wp.Id equals wpi.SalesWeeklyPlanId
                                              where wp.WeekStartDate >= fromDate && wp.WeekEndDate <= toDate &&
                                                    wp.UserId == userGroup.Key.UserId
                                              select wpi)
                                              .CountAsync();
                
                var completedPlanItems = await (from wp in _salesWeeklyPlanRepository.GetAll()
                                               join wpi in _salesWeeklyPlanItemRepository.GetAll() on wp.Id equals wpi.SalesWeeklyPlanId
                                               where wp.WeekStartDate >= fromDate && wp.WeekEndDate <= toDate &&
                                                     wp.UserId == userGroup.Key.UserId && wpi.IsCompleted
                                               select wpi)
                                               .CountAsync();
                
                var completionRate = userPlannedVisits > 0 ? (double)completedPlanItems / userPlannedVisits * 100 : 
                                   totalVisits > 0 ? 100.0 : 0.0; // If no plans but has visits, assume 100%
                
                userPerformance.Add(new UserPerformanceDto
                {
                    UserId = (int)userGroup.Key.Id,
                    UserName = (userGroup.Key.Name + " " + userGroup.Key.Surname).Trim(),
                    TeamName = userGroup.Key.TeamName ?? string.Empty,
                    TotalVisits = totalVisits,
                    CompletedVisits = totalVisits, // All logged visits are considered completed
                    LeadsGenerated = leadsGenerated,
                    CompletionRate = Math.Round(completionRate, 2),
                    SuccessRate = Math.Round(successRate, 2)
                });
            }

            userPerformance = userPerformance
                .OrderByDescending(x => x.TotalVisits)
                .ThenByDescending(x => x.SuccessRate)
                .Take(5)
                .ToList();

            var totalVisitsManager = await visitsQuery.CountAsync();
            
            // Calculate actual completion rate from weekly plan items
            var totalPlannedItems = await (from wp in _salesWeeklyPlanRepository.GetAll()
                                          join wpi in _salesWeeklyPlanItemRepository.GetAll() on wp.Id equals wpi.SalesWeeklyPlanId
                                          where wp.WeekStartDate >= fromDate && wp.WeekEndDate <= toDate
                                          select wpi)
                                          .CountAsync();
            
            var totalCompletedItems = await (from wp in _salesWeeklyPlanRepository.GetAll()
                                            join wpi in _salesWeeklyPlanItemRepository.GetAll() on wp.Id equals wpi.SalesWeeklyPlanId
                                            where wp.WeekStartDate >= fromDate && wp.WeekEndDate <= toDate && wpi.IsCompleted
                                            select wpi)
                                            .CountAsync();
            
            var actualCompletionRate = totalPlannedItems > 0 ? (double)totalCompletedItems / totalPlannedItems * 100 : 
                                     totalVisitsManager > 0 ? 100.0 : 0.0; // If no plans exist but visits do, assume 100%
            
            // Service interests - get services discussed in visits
            var serviceInterests = await (from vs in _salesVisitServiceRepository.GetAll()
                                         join visit in visitsQuery on vs.SalesVisitId equals visit.Id
                                         join service in _salesServiceRepository.GetAll() on vs.SalesServiceId equals service.Id
                                         where vs.IsDiscussed
                                         group vs by new { service.Id, service.Name } into g
                                         select new ServiceInterestDto
                                         {
                                             ServiceId = g.Key.Id,
                                             ServiceName = g.Key.Name,
                                             Count = g.Count(),
                                             Percentage = totalVisitsManager > 0 ? (double)g.Count() / totalVisitsManager * 100 : 0
                                         })
                                         .OrderByDescending(s => s.Count)
                                         .ToListAsync();
            
            // Area performances - actual calculations
            var areaPerformances = await (from visit in visitsQuery
                                         join company in _salesCompanyRepository.GetAll() on visit.SalesCompanyId equals company.Id
                                         join area in _salesAreaRepository.GetAll() on company.SalesAreaId equals area.Id into areaJoin
                                         from area in areaJoin.DefaultIfEmpty()
                                         where area != null
                                         group visit by new { area.Id, area.Name } into g
                                         select new AreaPerformanceDto
                                         {
                                             AreaId = g.Key.Id,
                                             AreaName = g.Key.Name,
                                             TotalVisits = g.Count(),
                                             LeadsGenerated = g.Count(v => v.Outcome > 50),
                                             SuccessRate = g.Average(v => (double?)v.Outcome) ?? 0,
                                             CompanyCount = g.Select(v => v.SalesCompanyId).Distinct().Count()
                                         })
                                         .OrderByDescending(a => a.TotalVisits)
                                         .ToListAsync();
            
            return new ManagerDashboardDto
            {
                TotalVisits = totalVisitsManager,
                TotalLeads = await visitsQuery.Where(v => v.Outcome > 50).CountAsync(),
                AverageCompletionRate = actualCompletionRate,
                AverageSuccessRate = totalVisitsManager > 0 ? await visitsQuery.AverageAsync(v => (double?)v.Outcome) ?? 0 : 0,
                TeamPerformances = teamPerformanceDtos,
                UserPerformances = userPerformance,
                ServiceInterests = serviceInterests,
                AreaPerformances = areaPerformances
            };
        }
    }
}