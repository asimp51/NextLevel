using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Domain.Repositories;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.SalesVisitManager.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesVisits)]
    public class SalesDashboardAppService : GRCAppServiceBase, ISalesDashboardAppService
    {
        private readonly IRepository<SalesVisit> _salesVisitRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesWeeklyPlan> _salesWeeklyPlanRepository;
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<User, long> _userRepository;

        public SalesDashboardAppService(
            IRepository<SalesVisit> salesVisitRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<User, long> userRepository)
        {
            _salesVisitRepository = salesVisitRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _salesAreaRepository = salesAreaRepository;
            _userRepository = userRepository;
        }

        public async Task<SalesDashboardDto> GetSalesDashboard()
        {
            var now = DateTime.Now;
            var weekStart = now.Date.AddDays(-(int)now.DayOfWeek);
            var weekEnd = weekStart.AddDays(7);

            var currentUserId = AbpSession.UserId;

            // Get visits this week for current user
            var visitsThisWeek = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == currentUserId &&
                            v.VisitDate >= weekStart &&
                            v.VisitDate < weekEnd)
                .ToListAsync();

            // Get weekly plan for target info
            var weeklyPlan = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.UserId == currentUserId &&
                            p.StartDate >= weekStart.AddDays(-1) &&
                            p.StartDate <= weekEnd)
                .FirstOrDefaultAsync();

            var dailyTarget = weeklyPlan?.DailyVisitTarget ?? 5;
            var weeklyTarget = dailyTarget * 5; // 5 working days

            // New leads this week (companies created this week)
            var newLeads = await _salesCompanyRepository.GetAll()
                .Where(c => c.CreationTime >= weekStart && c.CreationTime < weekEnd)
                .CountAsync();

            // Outcome distribution (all visits for current user in last 30 days)
            var last30Days = now.AddDays(-30);
            var recentVisitsForChart = await _salesVisitRepository.GetAll()
                .Where(v => v.CreatorUserId == currentUserId && v.VisitDate >= last30Days)
                .ToListAsync();

            var outcomeDistribution = new List<OutcomeDistributionDto>
            {
                new OutcomeDistributionDto { Label = L("Won"), Count = recentVisitsForChart.Count(v => v.Outcome == 100) },
                new OutcomeDistributionDto { Label = L("Committed"), Count = recentVisitsForChart.Count(v => v.Outcome >= 95 && v.Outcome < 100) },
                new OutcomeDistributionDto { Label = L("HighInterest"), Count = recentVisitsForChart.Count(v => v.Outcome >= 75 && v.Outcome < 95) },
                new OutcomeDistributionDto { Label = L("ModerateInterest"), Count = recentVisitsForChart.Count(v => v.Outcome >= 50 && v.Outcome < 75) },
                new OutcomeDistributionDto { Label = L("LowInterest"), Count = recentVisitsForChart.Count(v => v.Outcome >= 25 && v.Outcome < 50) },
                new OutcomeDistributionDto { Label = L("LeadQualification"), Count = recentVisitsForChart.Count(v => v.Outcome > 0 && v.Outcome < 25) },
                new OutcomeDistributionDto { Label = L("NoInterest"), Count = recentVisitsForChart.Count(v => v.Outcome == 0 || v.Outcome == null) }
            };

            // Weekly performance (visits per day this week)
            var weeklyPerformance = new List<WeeklyPerformanceDto>();
            for (int i = 0; i < 7; i++)
            {
                var day = weekStart.AddDays(i);
                weeklyPerformance.Add(new WeeklyPerformanceDto
                {
                    DayName = day.ToString("ddd"),
                    Visits = visitsThisWeek.Count(v => v.VisitDate.HasValue && v.VisitDate.Value.Date == day.Date),
                    Target = (i >= 1 && i <= 5) ? dailyTarget : 0 // Mon-Fri
                });
            }

            // Recent visits (last 10)
            var recentVisits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == currentUserId)
                .OrderByDescending(v => v.VisitDate)
                .Take(10)
                .Select(v => new RecentVisitDto
                {
                    VisitDate = v.VisitDate,
                    CompanyName = v.SalesCompanyFk != null ? v.SalesCompanyFk.Name : "",
                    Outcome = v.Outcome
                })
                .ToListAsync();

            // Visit locations (visits this week with company lat/lng)
            var visitLocations = visitsThisWeek
                .Where(v => v.SalesCompanyFk != null && v.SalesCompanyFk.Latitude.HasValue && v.SalesCompanyFk.Longitude.HasValue)
                .Select(v => new VisitLocationDto
                {
                    CompanyName = v.SalesCompanyFk.Name,
                    Latitude = v.SalesCompanyFk.Latitude,
                    Longitude = v.SalesCompanyFk.Longitude,
                    Outcome = v.Outcome,
                    VisitDate = v.VisitDate
                })
                .ToList();

            // AI Suggestions (rule-based)
            var suggestions = await GenerateSuggestions(currentUserId, visitsThisWeek.Count, weeklyTarget, last30Days);

            // Pipeline summary
            var pipelineSummary = await GetPipelineSummary();

            return new SalesDashboardDto
            {
                TotalVisitsThisWeek = visitsThisWeek.Count,
                CompletedVisitsThisWeek = visitsThisWeek.Count(v => v.Outcome > 0),
                RemainingVisitsThisWeek = Math.Max(0, weeklyTarget - visitsThisWeek.Count),
                NewLeadsThisWeek = newLeads,
                OutcomeDistribution = outcomeDistribution,
                WeeklyPerformance = weeklyPerformance,
                RecentVisits = recentVisits,
                Suggestions = suggestions,
                VisitLocations = visitLocations,
                PipelineSummary = pipelineSummary
            };
        }

        public async Task<ManagerDashboardDto> GetManagerDashboard()
        {
            var now = DateTime.Now;
            var weekStart = now.Date.AddDays(-(int)now.DayOfWeek);
            var weekEnd = weekStart.AddDays(7);

            // All visits this week
            var allVisitsThisWeek = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .ThenInclude(c => c.SalesAreaFk)
                .Where(v => v.VisitDate >= weekStart && v.VisitDate < weekEnd)
                .ToListAsync();

            // Look up creator user names for leaderboard
            var creatorUserIds = allVisitsThisWeek
                .Where(v => v.CreatorUserId.HasValue)
                .Select(v => v.CreatorUserId.Value)
                .Distinct()
                .ToList();
            var creatorUsers = await _userRepository.GetAll()
                .Where(u => creatorUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.Name, u.Surname })
                .ToListAsync();
            var userNameMap = creatorUsers.ToDictionary(u => u.Id, u => u.Name + " " + u.Surname);

            // Active team members
            var teamMembers = await _salesTeamMemberRepository.GetAll()
                .Include(tm => tm.UserFk)
                .ToListAsync();

            var activeReps = teamMembers.Select(tm => tm.UserId).Distinct().Count();

            // New leads this week
            var newLeads = await _salesCompanyRepository.GetAll()
                .Where(c => c.CreationTime >= weekStart && c.CreationTime < weekEnd)
                .CountAsync();

            // Weekly plans for target calculation
            var weeklyPlans = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.StartDate >= weekStart.AddDays(-1) && p.StartDate <= weekEnd)
                .ToListAsync();

            var totalWeeklyTarget = weeklyPlans.Sum(p => (p.DailyVisitTarget ?? 5) * 5);
            if (totalWeeklyTarget == 0) totalWeeklyTarget = activeReps * 25;

            var targetCompletion = totalWeeklyTarget > 0
                ? (int)Math.Round((double)allVisitsThisWeek.Count / totalWeeklyTarget * 100)
                : 0;

            // Leaderboard - visits by creator user
            var leaderboard = allVisitsThisWeek
                .Where(v => v.CreatorUserId.HasValue)
                .GroupBy(v => v.CreatorUserId.Value)
                .Select(g =>
                {
                    var userName = userNameMap.ContainsKey(g.Key) ? userNameMap[g.Key] : "User " + g.Key;
                    var userPlan = weeklyPlans.FirstOrDefault(p => p.UserId == g.Key);
                    var userTarget = (userPlan?.DailyVisitTarget ?? 5) * 5;
                    return new TeamMemberPerformanceDto
                    {
                        Name = userName,
                        Visits = g.Count(),
                        Target = userTarget,
                        CompletionPercent = userTarget > 0 ? (int)Math.Round((double)g.Count() / userTarget * 100) : 0
                    };
                })
                .OrderByDescending(x => x.Visits)
                .Take(10)
                .ToList();

            // Area performance
            var areaPerformance = allVisitsThisWeek
                .Where(v => v.SalesCompanyFk?.SalesAreaFk != null)
                .GroupBy(v => v.SalesCompanyFk.SalesAreaFk.Name)
                .Select(g => new AreaPerformanceDto
                {
                    AreaName = g.Key,
                    Visits = g.Count(),
                    AvgOutcome = (int)Math.Round(g.Average(v => v.Outcome ?? 0))
                })
                .OrderByDescending(x => x.Visits)
                .ToList();

            // Alerts
            var alerts = GenerateManagerAlerts(allVisitsThisWeek.Count, totalWeeklyTarget, activeReps, leaderboard);

            // Pipeline summary
            var pipelineSummary = await GetPipelineSummary();

            return new ManagerDashboardDto
            {
                TotalTeamVisits = allVisitsThisWeek.Count,
                TeamTargetCompletion = targetCompletion,
                TotalLeads = newLeads,
                ActiveSalesReps = activeReps,
                Leaderboard = leaderboard,
                AreaPerformance = areaPerformance,
                Alerts = alerts,
                PipelineSummary = pipelineSummary
            };
        }

        private async Task<List<AiSuggestionDto>> GenerateSuggestions(long? userId, int visitsThisWeek, int weeklyTarget, DateTime since)
        {
            var suggestions = new List<AiSuggestionDto>();

            // 1. Target progress alert
            var daysLeft = Math.Max(0, 5 - (int)DateTime.Now.DayOfWeek);
            var remaining = weeklyTarget - visitsThisWeek;
            if (remaining > 0 && daysLeft > 0)
            {
                suggestions.Add(new AiSuggestionDto
                {
                    Icon = "fas fa-bullseye",
                    Title = "Weekly Target Progress",
                    Description = $"You have {remaining} visits remaining to meet your weekly target. That's about {Math.Ceiling((double)remaining / daysLeft)} visits per day for the remaining {daysLeft} day(s).",
                    Type = "target"
                });
            }
            else if (remaining <= 0)
            {
                suggestions.Add(new AiSuggestionDto
                {
                    Icon = "fas fa-trophy",
                    Title = "Target Achieved!",
                    Description = "You've met your weekly visit target. Keep up the great work!",
                    Type = "success"
                });
            }

            // 2. Unvisited companies (not visited in 30+ days)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var unvisitedCompanies = await _salesCompanyRepository.GetAll()
                .Where(c => c.IsActive && (c.LastVisitDate == null || c.LastVisitDate < thirtyDaysAgo))
                .CountAsync();

            if (unvisitedCompanies > 0)
            {
                suggestions.Add(new AiSuggestionDto
                {
                    Icon = "fas fa-building",
                    Title = "Unvisited Companies",
                    Description = $"{unvisitedCompanies} active companies haven't been visited in the last 30 days. Consider scheduling follow-up visits.",
                    Type = "followup"
                });
            }

            // 3. Follow-up on high-interest visits
            var highInterestVisits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == userId &&
                            v.Outcome >= 60 &&
                            v.VisitDate >= since &&
                            v.VisitDate < DateTime.Now.AddDays(-7))
                .OrderByDescending(v => v.Outcome)
                .Take(3)
                .ToListAsync();

            foreach (var visit in highInterestVisits)
            {
                var companyName = visit.SalesCompanyFk?.Name ?? "Unknown";
                var daysSince = (DateTime.Now - (visit.VisitDate ?? DateTime.Now)).Days;
                suggestions.Add(new AiSuggestionDto
                {
                    Icon = "fas fa-phone",
                    Title = $"Follow up: {companyName}",
                    Description = $"{companyName} showed {visit.Outcome}% interest {daysSince} days ago. A timely follow-up could convert this lead.",
                    Type = "followup"
                });
            }

            // 4. Best performing area
            var areaStats = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .ThenInclude(c => c.SalesAreaFk)
                .Where(v => v.CreatorUserId == userId && v.VisitDate >= since && v.SalesCompanyFk.SalesAreaFk != null)
                .GroupBy(v => v.SalesCompanyFk.SalesAreaFk.Name)
                .Select(g => new { Area = g.Key, AvgOutcome = g.Average(v => v.Outcome ?? 0), Count = g.Count() })
                .OrderByDescending(x => x.AvgOutcome)
                .FirstOrDefaultAsync();

            if (areaStats != null && areaStats.Count >= 3)
            {
                suggestions.Add(new AiSuggestionDto
                {
                    Icon = "fas fa-map-marker-alt",
                    Title = $"Top Area: {areaStats.Area}",
                    Description = $"{areaStats.Area} has your highest average outcome ({(int)areaStats.AvgOutcome}%) across {areaStats.Count} visits. Focus more effort here.",
                    Type = "insight"
                });
            }

            return suggestions;
        }

        private async Task<List<PipelineStatusSummaryDto>> GetPipelineSummary()
        {
            var pipelineSummary = await _salesCompanyRepository.GetAll()
                .Where(c => c.IsActive && c.PipelineStatus.HasValue)
                .GroupBy(c => c.PipelineStatus.Value)
                .Select(g => new PipelineStatusSummaryDto { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var statusConfig = new Dictionary<int, (string Label, string Color, string Icon)>
            {
                {1, ("Lead", "#6c757d", "fa-user-plus")},
                {2, ("Qualified", "#17a2b8", "fa-clipboard-check")},
                {3, ("Opportunity", "#ffc107", "fa-bullseye")},
                {4, ("Customer / Won", "#28a745", "fa-trophy")},
                {5, ("Lost", "#dc3545", "fa-times-circle")},
                {6, ("Dormant", "#343a40", "fa-moon")}
            };

            foreach (var item in pipelineSummary)
            {
                if (statusConfig.TryGetValue(item.Status, out var cfg))
                {
                    item.Label = cfg.Label;
                    item.Color = cfg.Color;
                    item.Icon = cfg.Icon;
                }
            }

            return pipelineSummary;
        }

        private List<AlertDto> GenerateManagerAlerts(int totalVisits, int totalTarget, int activeReps, List<TeamMemberPerformanceDto> leaderboard)
        {
            var alerts = new List<AlertDto>();

            // Target alert
            var completionPct = totalTarget > 0 ? (double)totalVisits / totalTarget * 100 : 0;
            var dayOfWeek = (int)DateTime.Now.DayOfWeek;
            var expectedPct = dayOfWeek > 0 ? (double)dayOfWeek / 5 * 100 : 20;

            if (completionPct < expectedPct * 0.7)
            {
                alerts.Add(new AlertDto
                {
                    Icon = "fas fa-exclamation-triangle",
                    Message = $"Team is behind schedule. {totalVisits}/{totalTarget} visits completed ({(int)completionPct}%). Expected: {(int)expectedPct}%.",
                    Type = "warning"
                });
            }

            // Underperforming reps
            var underperformers = leaderboard.Where(l => l.CompletionPercent < 30).ToList();
            if (underperformers.Any())
            {
                alerts.Add(new AlertDto
                {
                    Icon = "fas fa-user-clock",
                    Message = $"{underperformers.Count} team member(s) are below 30% of their weekly target. Consider checking in.",
                    Type = "info"
                });
            }

            // Top performer
            var topPerformer = leaderboard.FirstOrDefault();
            if (topPerformer != null && topPerformer.CompletionPercent >= 80)
            {
                alerts.Add(new AlertDto
                {
                    Icon = "fas fa-star",
                    Message = $"{topPerformer.Name} is leading with {topPerformer.Visits} visits ({topPerformer.CompletionPercent}% of target).",
                    Type = "success"
                });
            }

            return alerts;
        }

        public async Task<bool> IsCurrentUserManager()
        {
            var currentUserId = AbpSession.UserId;
            if (!currentUserId.HasValue) return false;

            var currentUserIdString = currentUserId.Value.ToString();

            var hasSubordinates = await _userRepository.GetAll()
                .AsNoTracking()
                .AnyAsync(u =>
                    u.ManagerId == currentUserId.Value ||
                    (!string.IsNullOrEmpty(u.ManagerIds) &&
                        (u.ManagerIds == currentUserIdString ||
                         u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                         u.ManagerIds.EndsWith("," + currentUserIdString) ||
                         u.ManagerIds.Contains("," + currentUserIdString + ","))));

            return hasSubordinates;
        }
    }
}
