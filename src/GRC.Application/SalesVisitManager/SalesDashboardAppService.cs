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
using Newtonsoft.Json;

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
        private readonly IRepository<SalesService> _salesServiceRepository;
        private readonly IRepository<SalesWeeklyPlanItem> _salesWeeklyPlanItemRepository;

        public SalesDashboardAppService(
            IRepository<SalesVisit> salesVisitRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<User, long> userRepository,
            IRepository<SalesService> salesServiceRepository,
            IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository)
        {
            _salesVisitRepository = salesVisitRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _salesAreaRepository = salesAreaRepository;
            _userRepository = userRepository;
            _salesServiceRepository = salesServiceRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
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

            var currentUserId = AbpSession.UserId;
            var currentUserIdString = currentUserId.HasValue ? currentUserId.Value.ToString() : "";

            // Get all sales user IDs from two sources:
            // 1. IsTeam=true  → users from SalesTeamMember table
            // 2. IsTeam=false → ManagerId on SalesTeam IS the individual salesperson
            var teamMemberUserIds = await _salesTeamMemberRepository.GetAll()
                .Include(tm => tm.SalesTeamFk)
                .Where(tm => tm.SalesTeamFk != null && tm.SalesTeamFk.IsTeam)
                .Select(tm => tm.UserId)
                .Distinct()
                .ToListAsync();

            var individualUserIds = await _salesTeamRepository.GetAll()
                .Where(t => !t.IsTeam && t.ManagerId.HasValue)
                .Select(t => t.ManagerId.Value)
                .Distinct()
                .ToListAsync();

            var allSalesUserIds = teamMemberUserIds.Union(individualUserIds).Distinct().ToList();

            // Scope to current manager's people:
            // Check if current user manages any SalesTeams (IsTeam=true)
            var managedTeamIds = await _salesTeamRepository.GetAll()
                .Where(t => t.IsTeam && t.ManagerId == currentUserId)
                .Select(t => t.Id)
                .ToListAsync();

            var managedTeamMemberIds = managedTeamIds.Any()
                ? await _salesTeamMemberRepository.GetAll()
                    .Where(tm => managedTeamIds.Contains(tm.SalesTeamId))
                    .Select(tm => tm.UserId)
                    .Distinct()
                    .ToListAsync()
                : new List<long>();

            // Also check subordinates via User.ManagerId/ManagerIds
            var managerSubordinateIds = await _userRepository.GetAll()
                .Where(u =>
                    u.ManagerId == currentUserId.Value ||
                    (!string.IsNullOrEmpty(u.ManagerIds) &&
                        (u.ManagerIds == currentUserIdString ||
                         u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                         u.ManagerIds.EndsWith("," + currentUserIdString) ||
                         u.ManagerIds.Contains("," + currentUserIdString + ","))))
                .Select(u => u.Id)
                .ToListAsync();

            // Combine team members + subordinates, then intersect with all sales users
            var myPeopleIds = managedTeamMemberIds.Union(managerSubordinateIds).Distinct().ToList();

            List<long> salesUserIds;
            if (myPeopleIds.Any())
            {
                // Manager view: only my people who are sales users
                salesUserIds = myPeopleIds.Intersect(allSalesUserIds).ToList();
                // If none matched (edge case), use myPeopleIds directly
                if (!salesUserIds.Any())
                    salesUserIds = myPeopleIds;
            }
            else
            {
                // Admin/global view: show all sales users
                salesUserIds = allSalesUserIds;
            }

            // All visits this week — filtered to sales users only
            var allVisitsThisWeek = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .ThenInclude(c => c.SalesAreaFk)
                .Where(v => v.VisitDate >= weekStart && v.VisitDate < weekEnd
                    && v.CreatorUserId.HasValue && salesUserIds.Contains(v.CreatorUserId.Value))
                .ToListAsync();

            // Look up creator user names
            var creatorUserIds = allVisitsThisWeek
                .Where(v => v.CreatorUserId.HasValue)
                .Select(v => v.CreatorUserId.Value)
                .Distinct()
                .ToList();

            // Include all sales users in name map (even those with 0 visits this week)
            var allRelevantUserIds = salesUserIds.Union(creatorUserIds).Distinct().ToList();

            var creatorUsers = await _userRepository.GetAll()
                .Where(u => allRelevantUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.Name, u.Surname })
                .ToListAsync();
            var userNameMap = creatorUsers.ToDictionary(u => u.Id, u => u.Name + " " + u.Surname);

            var activeReps = salesUserIds.Count;

            // New leads this week
            var newLeads = await _salesCompanyRepository.GetAll()
                .Where(c => c.CreationTime >= weekStart && c.CreationTime < weekEnd)
                .CountAsync();

            // Weekly plans for target calculation — filtered to sales users
            var weeklyPlans = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.StartDate >= weekStart.AddDays(-1) && p.StartDate <= weekEnd
                    && p.UserId.HasValue && salesUserIds.Contains(p.UserId.Value))
                .ToListAsync();

            var totalWeeklyTarget = weeklyPlans.Sum(p => (p.DailyVisitTarget ?? 5) * 5);
            if (totalWeeklyTarget == 0) totalWeeklyTarget = activeReps * 25;

            var targetCompletion = totalWeeklyTarget > 0
                ? (int)Math.Round((double)allVisitsThisWeek.Count / totalWeeklyTarget * 100)
                : 0;

            // Leaderboard - visits by creator user (include subordinates with 0 visits)
            var visitsByUser = allVisitsThisWeek
                .Where(v => v.CreatorUserId.HasValue)
                .GroupBy(v => v.CreatorUserId.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            var leaderboardUserIds = salesUserIds.Union(creatorUserIds).Distinct().ToList();

            var leaderboard = leaderboardUserIds
                .Select(uid =>
                {
                    var userName = userNameMap.ContainsKey(uid) ? userNameMap[uid] : "User " + uid;
                    var userPlan = weeklyPlans.FirstOrDefault(p => p.UserId == uid);
                    var userTarget = (userPlan?.DailyVisitTarget ?? 5) * 5;
                    var visits = visitsByUser.ContainsKey(uid) ? visitsByUser[uid] : 0;
                    return new TeamMemberPerformanceDto
                    {
                        UserId = uid,
                        Name = userName,
                        Visits = visits,
                        Target = userTarget,
                        CompletionPercent = userTarget > 0 ? (int)Math.Round((double)visits / userTarget * 100) : 0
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

            // --- NEW: Outcome Distribution (team-wide, last 30 days) ---
            var last30Days = now.AddDays(-30);
            var teamRecentVisits = await _salesVisitRepository.GetAll()
                .Where(v => v.VisitDate >= last30Days
                    && v.CreatorUserId.HasValue && salesUserIds.Contains(v.CreatorUserId.Value))
                .ToListAsync();

            var outcomeDistribution = new List<OutcomeDistributionDto>
            {
                new OutcomeDistributionDto { Label = L("Won"), Count = teamRecentVisits.Count(v => v.Outcome == 100) },
                new OutcomeDistributionDto { Label = L("Committed"), Count = teamRecentVisits.Count(v => v.Outcome >= 95 && v.Outcome < 100) },
                new OutcomeDistributionDto { Label = L("HighInterest"), Count = teamRecentVisits.Count(v => v.Outcome >= 75 && v.Outcome < 95) },
                new OutcomeDistributionDto { Label = L("ModerateInterest"), Count = teamRecentVisits.Count(v => v.Outcome >= 50 && v.Outcome < 75) },
                new OutcomeDistributionDto { Label = L("LowInterest"), Count = teamRecentVisits.Count(v => v.Outcome >= 25 && v.Outcome < 50) },
                new OutcomeDistributionDto { Label = L("LeadQualification"), Count = teamRecentVisits.Count(v => v.Outcome > 0 && v.Outcome < 25) },
                new OutcomeDistributionDto { Label = L("NoInterest"), Count = teamRecentVisits.Count(v => v.Outcome == 0 || v.Outcome == null) }
            };

            // --- NEW: Team Visit Locations ---
            var repColorPalette = new[] { "#341F97", "#E91E63", "#00BCD4", "#FF9800", "#4CAF50", "#9C27B0", "#FF5722", "#3F51B5", "#009688", "#795548" };
            var repColorMap = new Dictionary<long, string>();
            var colorIndex = 0;
            foreach (var uid in creatorUserIds)
            {
                repColorMap[uid] = repColorPalette[colorIndex % repColorPalette.Length];
                colorIndex++;
            }

            var teamVisitLocations = allVisitsThisWeek
                .Where(v => v.SalesCompanyFk != null && v.SalesCompanyFk.Latitude.HasValue && v.SalesCompanyFk.Longitude.HasValue && v.CreatorUserId.HasValue)
                .Select(v => new TeamVisitLocationDto
                {
                    CompanyName = v.SalesCompanyFk.Name,
                    Latitude = v.SalesCompanyFk.Latitude,
                    Longitude = v.SalesCompanyFk.Longitude,
                    Outcome = v.Outcome,
                    VisitDate = v.VisitDate,
                    CreatorUserId = v.CreatorUserId.Value,
                    RepName = userNameMap.ContainsKey(v.CreatorUserId.Value) ? userNameMap[v.CreatorUserId.Value] : "User " + v.CreatorUserId,
                    RepColor = repColorMap.ContainsKey(v.CreatorUserId.Value) ? repColorMap[v.CreatorUserId.Value] : "#999"
                })
                .ToList();

            // --- NEW: Week-over-Week Trend ---
            var lastWeekStart = weekStart.AddDays(-7);
            var twoWeeksAgoStart = weekStart.AddDays(-14);
            var threeWeekVisits = await _salesVisitRepository.GetAll()
                .Where(v => v.VisitDate >= twoWeeksAgoStart && v.VisitDate < weekEnd
                    && v.CreatorUserId.HasValue && salesUserIds.Contains(v.CreatorUserId.Value))
                .ToListAsync();

            var weekOverWeekTrend = new List<WeekOverWeekTrendDto>();
            for (int i = 0; i < 7; i++)
            {
                var thisDay = weekStart.AddDays(i).Date;
                var lastDay = lastWeekStart.AddDays(i).Date;
                var twoWeeksDay = twoWeeksAgoStart.AddDays(i).Date;
                weekOverWeekTrend.Add(new WeekOverWeekTrendDto
                {
                    DayName = thisDay.ToString("ddd"),
                    ThisWeek = threeWeekVisits.Count(v => v.VisitDate.HasValue && v.VisitDate.Value.Date == thisDay),
                    LastWeek = threeWeekVisits.Count(v => v.VisitDate.HasValue && v.VisitDate.Value.Date == lastDay),
                    TwoWeeksAgo = threeWeekVisits.Count(v => v.VisitDate.HasValue && v.VisitDate.Value.Date == twoWeeksDay)
                });
            }

            // --- NEW: Overdue Follow-ups ---
            var sevenDaysAgo = now.AddDays(-7);
            var overdueCompanies = await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Where(c => c.IsActive && c.InterestLevel.HasValue && c.InterestLevel >= 75
                    && (c.LastVisitDate == null || c.LastVisitDate < sevenDaysAgo))
                .OrderByDescending(c => c.InterestLevel)
                .Take(20)
                .ToListAsync();

            var overdueFollowUps = new List<OverdueFollowUpDto>();
            foreach (var company in overdueCompanies)
            {
                var lastVisitor = company.LastVisitDate.HasValue
                    ? await _salesVisitRepository.GetAll()
                        .Where(v => v.SalesCompanyFk != null && v.SalesCompanyFk.Id == company.Id)
                        .OrderByDescending(v => v.VisitDate)
                        .Select(v => v.CreatorUserId)
                        .FirstOrDefaultAsync()
                    : null;

                var visitorName = lastVisitor.HasValue && userNameMap.ContainsKey(lastVisitor.Value)
                    ? userNameMap[lastVisitor.Value]
                    : null;

                if (visitorName == null && lastVisitor.HasValue)
                {
                    var usr = await _userRepository.GetAll().Where(u => u.Id == lastVisitor.Value).Select(u => new { u.Name, u.Surname }).FirstOrDefaultAsync();
                    visitorName = usr != null ? usr.Name + " " + usr.Surname : null;
                }

                overdueFollowUps.Add(new OverdueFollowUpDto
                {
                    CompanyId = company.Id,
                    CompanyName = company.Name,
                    AreaName = company.SalesAreaFk?.Name,
                    InterestLevel = company.InterestLevel,
                    LastVisitDate = company.LastVisitDate,
                    DaysSinceVisit = company.LastVisitDate.HasValue ? (int)(now - company.LastVisitDate.Value).TotalDays : 9999,
                    LastVisitedBy = visitorName
                });
            }

            // --- NEW: Revenue Pipeline ---
            var revenueVisits = await _salesVisitRepository.GetAll()
                .Where(v => v.EstimatedValue.HasValue && v.EstimatedValue > 0 && v.PipelineStatus.HasValue
                    && v.CreatorUserId.HasValue && salesUserIds.Contains(v.CreatorUserId.Value))
                .ToListAsync();

            var revenueStatusConfig = new Dictionary<int, (string Label, string Color, string Icon)>
            {
                {1, ("Lead", "#6c757d", "fa-user-plus")},
                {2, ("Qualified", "#17a2b8", "fa-clipboard-check")},
                {3, ("Opportunity", "#ffc107", "fa-bullseye")},
                {4, ("Customer / Won", "#28a745", "fa-trophy")},
                {5, ("Lost", "#dc3545", "fa-times-circle")},
                {6, ("Dormant", "#343a40", "fa-moon")}
            };

            var revenuePipeline = revenueVisits
                .GroupBy(v => v.PipelineStatus.Value)
                .Select(g =>
                {
                    var cfg = revenueStatusConfig.ContainsKey(g.Key) ? revenueStatusConfig[g.Key] : ("Unknown", "#999", "fa-question");
                    return new RevenuePipelineDto
                    {
                        Status = g.Key,
                        Label = cfg.Item1,
                        Color = cfg.Item2,
                        Icon = cfg.Item3,
                        TotalValue = g.Sum(v => v.EstimatedValue ?? 0),
                        DealCount = g.Count()
                    };
                })
                .OrderBy(r => r.Status)
                .ToList();

            var totalPipelineRevenue = revenuePipeline.Sum(r => r.TotalValue);

            // --- NEW: Team Activity Heatmap ---
            var dayNames = new List<string>();
            for (int i = 0; i < 7; i++)
                dayNames.Add(weekStart.AddDays(i).ToString("ddd"));

            // Include all subordinates in heatmap (even those with 0 visits)
            var heatmapUserIds = salesUserIds.Union(creatorUserIds).Distinct().ToList();

            var heatmapReps = new List<HeatmapRepRow>();
            foreach (var uid in heatmapUserIds)
            {
                var repName = userNameMap.ContainsKey(uid) ? userNameMap[uid] : "User " + uid;
                var dayCounts = new List<int>();
                for (int i = 0; i < 7; i++)
                {
                    var day = weekStart.AddDays(i).Date;
                    dayCounts.Add(allVisitsThisWeek.Count(v => v.CreatorUserId == uid && v.VisitDate.HasValue && v.VisitDate.Value.Date == day));
                }
                heatmapReps.Add(new HeatmapRepRow { UserId = uid, RepName = repName, DayCounts = dayCounts });
            }

            var teamActivityHeatmap = new TeamActivityHeatmapDto
            {
                Days = dayNames,
                Reps = heatmapReps
            };

            return new ManagerDashboardDto
            {
                TotalTeamVisits = allVisitsThisWeek.Count,
                TeamTargetCompletion = targetCompletion,
                TotalLeads = newLeads,
                ActiveSalesReps = activeReps,
                TotalPipelineRevenue = totalPipelineRevenue,
                OverdueCount = overdueCompanies.Count,
                Leaderboard = leaderboard,
                AreaPerformance = areaPerformance,
                Alerts = alerts,
                PipelineSummary = pipelineSummary,
                OutcomeDistribution = outcomeDistribution,
                TeamVisitLocations = teamVisitLocations,
                WeekOverWeekTrend = weekOverWeekTrend,
                OverdueFollowUps = overdueFollowUps,
                RevenuePipeline = revenuePipeline,
                TeamActivityHeatmap = teamActivityHeatmap
            };
        }

        public async Task<RepDrillDownDto> GetRepDrillDown(long userId)
        {
            var now = DateTime.Now;
            var weekStart = now.Date.AddDays(-(int)now.DayOfWeek);
            var weekEnd = weekStart.AddDays(7);
            var last30Days = now.AddDays(-30);

            // User info
            var user = await _userRepository.GetAll()
                .Where(u => u.Id == userId)
                .Select(u => new { u.Name, u.Surname })
                .FirstOrDefaultAsync();
            var userName = user != null ? user.Name + " " + user.Surname : "User " + userId;

            // Role from team member
            var teamMember = await _salesTeamMemberRepository.GetAll()
                .Where(tm => tm.UserId == userId)
                .FirstOrDefaultAsync();
            var role = teamMember?.Role ?? "";

            // Visits this week
            var visitsThisWeek = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == userId && v.VisitDate >= weekStart && v.VisitDate < weekEnd)
                .ToListAsync();

            // Weekly plan target
            var weeklyPlan = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.UserId == userId && p.StartDate >= weekStart.AddDays(-1) && p.StartDate <= weekEnd)
                .FirstOrDefaultAsync();
            var dailyTarget = weeklyPlan?.DailyVisitTarget ?? 5;
            var weeklyTarget = dailyTarget * 5;
            var completionPercent = weeklyTarget > 0 ? (int)Math.Round((double)visitsThisWeek.Count / weeklyTarget * 100) : 0;

            // Last 30 days visits
            var last30DaysVisits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == userId && v.VisitDate >= last30Days)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync();

            // Outcome distribution
            var outcomeDistribution = new List<OutcomeDistributionDto>
            {
                new OutcomeDistributionDto { Label = L("Won"), Count = last30DaysVisits.Count(v => v.Outcome == 100) },
                new OutcomeDistributionDto { Label = L("Committed"), Count = last30DaysVisits.Count(v => v.Outcome >= 95 && v.Outcome < 100) },
                new OutcomeDistributionDto { Label = L("HighInterest"), Count = last30DaysVisits.Count(v => v.Outcome >= 75 && v.Outcome < 95) },
                new OutcomeDistributionDto { Label = L("ModerateInterest"), Count = last30DaysVisits.Count(v => v.Outcome >= 50 && v.Outcome < 75) },
                new OutcomeDistributionDto { Label = L("LowInterest"), Count = last30DaysVisits.Count(v => v.Outcome >= 25 && v.Outcome < 50) },
                new OutcomeDistributionDto { Label = L("LeadQualification"), Count = last30DaysVisits.Count(v => v.Outcome > 0 && v.Outcome < 25) },
                new OutcomeDistributionDto { Label = L("NoInterest"), Count = last30DaysVisits.Count(v => v.Outcome == 0 || v.Outcome == null) }
            };

            // Recent 5 visits
            var recentVisits = last30DaysVisits.Take(5).Select(v => new RecentVisitDto
            {
                VisitDate = v.VisitDate,
                CompanyName = v.SalesCompanyFk?.Name ?? "",
                Outcome = v.Outcome
            }).ToList();

            // Companies covered (distinct, top 10)
            var companiesCovered = last30DaysVisits
                .Where(v => v.SalesCompanyFk != null)
                .Select(v => v.SalesCompanyFk.Name)
                .Distinct()
                .Take(10)
                .ToList();

            // Estimated revenue
            var estimatedRevenue = last30DaysVisits
                .Where(v => v.EstimatedValue.HasValue)
                .Sum(v => v.EstimatedValue ?? 0);

            // Average outcome
            var avgOutcome = last30DaysVisits.Any(v => v.Outcome.HasValue)
                ? (int)Math.Round(last30DaysVisits.Where(v => v.Outcome.HasValue).Average(v => v.Outcome.Value))
                : 0;

            return new RepDrillDownDto
            {
                UserId = userId,
                Name = userName,
                Role = role,
                VisitsThisWeek = visitsThisWeek.Count,
                CompletionPercent = completionPercent,
                AvgOutcome = avgOutcome,
                EstimatedRevenue = estimatedRevenue,
                OutcomeDistribution = outcomeDistribution,
                RecentVisits = recentVisits,
                CompaniesCovered = companiesCovered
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

        public async Task<DailyVisitPerformanceDto> GetDailyVisitPerformance(DateTime date, long? userId)
        {
            var targetUserId = userId ?? AbpSession.UserId;
            var targetDate = date.Date;

            // Get user name
            var userName = "";
            if (targetUserId.HasValue)
            {
                var user = await _userRepository.FirstOrDefaultAsync(targetUserId.Value);
                userName = user != null ? $"{user.Name} {user.Surname}" : "";
            }

            // Get all visits for this date by this user
            var visits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == targetUserId &&
                            v.VisitDate.HasValue &&
                            v.VisitDate.Value.Date == targetDate)
                .ToListAsync();

            // Get plan IDs where this user is the assignee or creator
            var userPlanIds = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.UserId == targetUserId || p.CreatorUserId == targetUserId)
                .Select(p => p.Id)
                .ToListAsync();

            // Get weekly plan items for this date
            var planItems = await _salesWeeklyPlanItemRepository.GetAll()
                .Where(pi => pi.PlannedDate.HasValue &&
                             pi.PlannedDate.Value.Date == targetDate &&
                             pi.SalesWeeklyPlanId.HasValue &&
                             userPlanIds.Contains(pi.SalesWeeklyPlanId.Value) &&
                             !pi.IsUnplanned)
                .ToListAsync();

            // Get unplanned items for this date
            var unplannedItems = await _salesWeeklyPlanItemRepository.GetAll()
                .Where(pi => pi.PlannedDate.HasValue &&
                             pi.PlannedDate.Value.Date == targetDate &&
                             pi.SalesWeeklyPlanId.HasValue &&
                             userPlanIds.Contains(pi.SalesWeeklyPlanId.Value) &&
                             pi.IsUnplanned)
                .ToListAsync();

            // Week label
            var weekStart = targetDate.AddDays(-(int)targetDate.DayOfWeek);
            var weekLabel = $"Week {weekStart:yyMMdd} – {userName} (planned vs actual)";

            // KPI: planned, conducted, open tasks
            var plannedCount = planItems.Count;
            var unplannedCount = unplannedItems.Count;
            var conductedCount = visits.Count;

            // Open tasks from ActionsJson
            var openTasks = 0;
            foreach (var v in visits)
            {
                if (!string.IsNullOrEmpty(v.ActionsJson))
                {
                    try
                    {
                        var actions = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(v.ActionsJson);
                        if (actions != null)
                            openTasks += actions.Count(a =>
                            {
                                if (a.ContainsKey("isCompleted"))
                                {
                                    var val = a["isCompleted"];
                                    if (val is bool b) return !b;
                                    return val?.ToString() != "true" && val?.ToString() != "True";
                                }
                                return true;
                            });
                    }
                    catch { }
                }
            }

            // Estimated value
            var estimatedValue = visits.Where(v => v.EstimatedValue.HasValue).Sum(v => v.EstimatedValue.Value);
            var opportunitiesCount = visits.Count(v => v.EstimatedValue.HasValue && v.EstimatedValue.Value > 0);

            // Interest level breakdown
            var interestLevels = new List<InterestLevelBreakdownDto>
            {
                new InterestLevelBreakdownDto { Label = L("LeadQualification"), Count = visits.Count(v => v.Outcome > 0 && v.Outcome < 25), Percentage = 10 },
                new InterestLevelBreakdownDto { Label = L("LowInterest"), Count = visits.Count(v => v.Outcome >= 25 && v.Outcome < 50), Percentage = 25 },
                new InterestLevelBreakdownDto { Label = L("ModerateInterest"), Count = visits.Count(v => v.Outcome >= 50 && v.Outcome < 75), Percentage = 50 },
                new InterestLevelBreakdownDto { Label = L("HighInterest"), Count = visits.Count(v => v.Outcome >= 75 && v.Outcome < 100), Percentage = 75 },
                new InterestLevelBreakdownDto { Label = L("Won"), Count = visits.Count(v => v.Outcome == 100), Percentage = 100 }
            };

            // Top company values
            var topCompanyValues = visits
                .Where(v => v.SalesCompanyFk != null && v.EstimatedValue.HasValue && v.EstimatedValue.Value > 0)
                .GroupBy(v => v.SalesCompanyId)
                .Select(g => new CompanyValueDto
                {
                    CompanyName = g.First().SalesCompanyFk?.Name ?? "",
                    EstimatedValue = g.Sum(v => v.EstimatedValue ?? 0)
                })
                .OrderByDescending(c => c.EstimatedValue)
                .Take(5)
                .ToList();

            // Service interests: parse ServicesJson from each visit
            var allServices = await _salesServiceRepository.GetAll().ToListAsync();
            var serviceCompanyMap = new Dictionary<int, HashSet<int>>(); // serviceId -> set of companyIds

            foreach (var v in visits)
            {
                if (string.IsNullOrEmpty(v.ServicesJson) || !v.SalesCompanyId.HasValue) continue;
                try
                {
                    var svcItems = JsonConvert.DeserializeObject<List<ServiceItemJson>>(v.ServicesJson);
                    if (svcItems == null) continue;
                    foreach (var svc in svcItems)
                    {
                        if (!svc.ServiceId.HasValue) continue;
                        if (!serviceCompanyMap.ContainsKey(svc.ServiceId.Value))
                            serviceCompanyMap[svc.ServiceId.Value] = new HashSet<int>();
                        serviceCompanyMap[svc.ServiceId.Value].Add(v.SalesCompanyId.Value);
                    }
                }
                catch { }
            }

            var serviceInterests = serviceCompanyMap
                .Select(kv => new ServiceInterestDto
                {
                    ServiceName = allServices.FirstOrDefault(s => s.Id == kv.Key)?.Name ?? $"Service {kv.Key}",
                    CompanyCount = kv.Value.Count
                })
                .OrderByDescending(s => s.CompanyCount)
                .ToList();

            // Visited companies list
            var visitedCompanies = new List<DailyVisitedCompanyDto>();
            var companyGroups = visits.Where(v => v.SalesCompanyFk != null).GroupBy(v => v.SalesCompanyId);
            foreach (var g in companyGroups)
            {
                var company = g.First().SalesCompanyFk;
                var maxOutcome = g.Max(v => v.Outcome ?? 0);
                var serviceBadges = new List<string>();

                // Get service names from latest visit's ServicesJson
                var latestVisit = g.OrderByDescending(v => v.VisitDate).First();
                if (!string.IsNullOrEmpty(latestVisit.ServicesJson))
                {
                    try
                    {
                        var svcItems = JsonConvert.DeserializeObject<List<ServiceItemJson>>(latestVisit.ServicesJson);
                        if (svcItems != null)
                        {
                            foreach (var svc in svcItems)
                            {
                                if (svc.ServiceId.HasValue)
                                {
                                    var svcEntity = allServices.FirstOrDefault(s => s.Id == svc.ServiceId.Value);
                                    if (svcEntity != null)
                                    {
                                        // Use category or short name for badge
                                        serviceBadges.Add(svcEntity.Category ?? svcEntity.Name);
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Interest icon
                string interestIcon = "fas fa-circle";
                if (maxOutcome == 100) interestIcon = "fas fa-check-circle";
                else if (maxOutcome >= 75) interestIcon = "fas fa-arrow-circle-up";
                else if (maxOutcome >= 50) interestIcon = "fas fa-circle";
                else if (maxOutcome >= 25) interestIcon = "fas fa-exclamation-triangle";

                visitedCompanies.Add(new DailyVisitedCompanyDto
                {
                    CompanyId = company.Id,
                    CompanyName = company.Name,
                    ServiceBadges = serviceBadges,
                    InterestLevel = maxOutcome,
                    InterestIcon = interestIcon
                });
            }

            return new DailyVisitPerformanceDto
            {
                Date = targetDate,
                UserName = userName,
                WeekLabel = weekLabel,
                PlannedVisits = plannedCount + unplannedCount,
                ConductedVisits = conductedCount,
                OpenTasks = openTasks,
                EstimatedValueToday = estimatedValue,
                EstimatedValueCurrency = "SAR",
                OpportunitiesCount = opportunitiesCount,
                PlannedCount = plannedCount,
                UnplannedCount = unplannedCount,
                ConductedCount = conductedCount,
                InterestLevels = interestLevels,
                TopCompanyValues = topCompanyValues,
                ServiceInterests = serviceInterests,
                VisitedCompanies = visitedCompanies
            };
        }
    }
}
