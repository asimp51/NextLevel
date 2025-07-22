using System;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    public class SalesTargetsAppService : GRCAppServiceBase, ISalesTargetsAppService
    {
        private readonly IRepository<SalesTarget> _salesTargetRepository;
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<User, long> _userRepository;

        public SalesTargetsAppService(
            IRepository<SalesTarget> salesTargetRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<User, long> userRepository)
        {
            _salesTargetRepository = salesTargetRepository;
            _salesTeamRepository = salesTeamRepository;
            _userRepository = userRepository;
        }

        public async Task<PagedResultDto<SalesTargetDto>> GetSalesTargets(PagedAndSortedResultRequestDto input)
        {
            var query = _salesTargetRepository.GetAll()
                .Include(t => t.User)
                .Include(t => t.SalesTeam);

            var totalCount = await query.CountAsync();

            var targets = await query
                .OrderBy(input.Sorting ?? "Period DESC")
                .PageBy(input)
                .ToListAsync();

            var targetDtos = targets.Select(target => new SalesTargetDto
            {
                Id = target.Id,
                Period = target.Period,
                UserId = target.UserId,
                UserName = target.User?.FullName,
                SalesTeamId = target.SalesTeamId,
                SalesTeamName = target.SalesTeam?.Name,
                TargetType = target.TargetType,
                VisitTarget = target.VisitTarget,
                LeadTarget = target.LeadTarget,
                RevenueTarget = target.RevenueTarget,
                VisitAchieved = target.VisitAchieved,
                LeadAchieved = target.LeadAchieved,
                RevenueAchieved = target.RevenueAchieved,
                VisitAchievementRate = target.VisitTarget > 0 ? (double)target.VisitAchieved / target.VisitTarget * 100 : 0,
                LeadAchievementRate = target.LeadTarget > 0 ? (double)target.LeadAchieved / target.LeadTarget * 100 : 0,
                RevenueAchievementRate = target.RevenueTarget > 0 ? (double)target.RevenueAchieved / target.RevenueTarget * 100 : 0,
                Status = target.Status,
                Notes = target.Notes,
                CreationTime = target.CreationTime
            }).ToList();

            return new PagedResultDto<SalesTargetDto>(totalCount, targetDtos);
        }

        public async Task<SalesTargetDto> GetSalesTarget(int id)
        {
            var target = await _salesTargetRepository.GetAll()
                .Include(t => t.SalesUser)
                .ThenInclude(u => u.User)
                .Include(t => t.SalesTeam)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (target == null)
            {
                throw new Abp.UI.UserFriendlyException("Sales target not found");
            }

            return new SalesTargetDto
            {
                Id = target.Id,
                Period = target.Period,
                UserId = target.UserId,
                UserName = target.User?.FullName,
                SalesTeamId = target.SalesTeamId,
                SalesTeamName = target.SalesTeam?.Name,
                TargetType = target.TargetType,
                VisitTarget = target.VisitTarget,
                LeadTarget = target.LeadTarget,
                RevenueTarget = target.RevenueTarget,
                VisitAchieved = target.VisitAchieved,
                LeadAchieved = target.LeadAchieved,
                RevenueAchieved = target.RevenueAchieved,
                VisitAchievementRate = target.VisitTarget > 0 ? (double)target.VisitAchieved / target.VisitTarget * 100 : 0,
                LeadAchievementRate = target.LeadTarget > 0 ? (double)target.LeadAchieved / target.LeadTarget * 100 : 0,
                RevenueAchievementRate = target.RevenueTarget > 0 ? (double)target.RevenueAchieved / target.RevenueTarget * 100 : 0,
                Status = target.Status,
                Notes = target.Notes,
                CreationTime = target.CreationTime
            };
        }

        public async Task<SalesTargetDto> CreateSalesTarget(SalesTargetDto input)
        {
            var target = new SalesTarget
            {
                Period = input.Period,
                SalesUserId = input.SalesUserId,
                SalesTeamId = input.SalesTeamId,
                TargetType = input.TargetType,
                VisitTarget = input.VisitTarget,
                LeadTarget = input.LeadTarget,
                RevenueTarget = input.RevenueTarget,
                VisitAchieved = input.VisitAchieved ?? 0,
                LeadAchieved = input.LeadAchieved ?? 0,
                RevenueAchieved = input.RevenueAchieved ?? 0,
                Status = input.Status ?? "Active",
                Notes = input.Notes
            };

            var createdTarget = await _salesTargetRepository.InsertAsync(target);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesTarget(createdTarget.Id);
        }

        public async Task<SalesTargetDto> UpdateSalesTarget(SalesTargetDto input)
        {
            var target = await _salesTargetRepository.GetAsync(input.Id);
            
            target.Period = input.Period;
            target.SalesUserId = input.SalesUserId;
            target.SalesTeamId = input.SalesTeamId;
            target.TargetType = input.TargetType;
            target.VisitTarget = input.VisitTarget;
            target.LeadTarget = input.LeadTarget;
            target.RevenueTarget = input.RevenueTarget;
            target.VisitAchieved = input.VisitAchieved ?? target.VisitAchieved;
            target.LeadAchieved = input.LeadAchieved ?? target.LeadAchieved;
            target.RevenueAchieved = input.RevenueAchieved ?? target.RevenueAchieved;
            target.Status = input.Status ?? target.Status;
            target.Notes = input.Notes;

            await _salesTargetRepository.UpdateAsync(target);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesTarget(input.Id);
        }

        public async Task DeleteSalesTarget(int id)
        {
            await _salesTargetRepository.DeleteAsync(id);
        }

        public async Task<SalesTargetDto> GetCurrentUserTarget()
        {
            var currentUserId = AbpSession.UserId;
            if (!currentUserId.HasValue)
            {
                throw new Abp.UI.UserFriendlyException("User must be logged in");
            }

            // Get current month target directly for the user
            var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var target = await _salesTargetRepository.GetAll()
                .Include(t => t.User)
                .Include(t => t.SalesTeam)
                .FirstOrDefaultAsync(t => t.UserId == currentUserId.Value && t.Period == currentMonth);

            if (target == null)
            {
                // Create a default target for current month
                target = new SalesTarget
                {
                    Period = currentMonth,
                    UserId = currentUserId.Value,
                    SalesTeamId = null, // We'll set this based on team membership if needed
                    TargetType = "Monthly",
                    VisitTarget = 20, // Default monthly visit target
                    LeadTarget = 5,   // Default monthly lead target
                    RevenueTarget = 50000, // Default monthly revenue target
                    VisitAchieved = 0,
                    LeadAchieved = 0,
                    RevenueAchieved = 0,
                    Status = "Active",
                    Notes = "Auto-generated monthly target"
                };

                target = await _salesTargetRepository.InsertAsync(target);
                await CurrentUnitOfWork.SaveChangesAsync();

                // Reload with navigation properties
                target = await _salesTargetRepository.GetAll()
                    .Include(t => t.User)
                    .Include(t => t.SalesTeam)
                    .FirstOrDefaultAsync(t => t.Id == target.Id);
            }

            return new SalesTargetDto
            {
                Id = target.Id,
                Period = target.Period,
                UserId = target.UserId,
                UserName = target.User?.FullName,
                SalesTeamId = target.SalesTeamId,
                SalesTeamName = target.SalesTeam?.Name,
                TargetType = target.TargetType,
                VisitTarget = target.VisitTarget,
                LeadTarget = target.LeadTarget,
                RevenueTarget = target.RevenueTarget,
                VisitAchieved = target.VisitAchieved,
                LeadAchieved = target.LeadAchieved,
                RevenueAchieved = target.RevenueAchieved,
                VisitAchievementRate = target.VisitTarget > 0 ? (double)target.VisitAchieved / target.VisitTarget * 100 : 0,
                LeadAchievementRate = target.LeadTarget > 0 ? (double)target.LeadAchieved / target.LeadTarget * 100 : 0,
                RevenueAchievementRate = target.RevenueTarget > 0 ? (double)target.RevenueAchieved / target.RevenueTarget * 100 : 0,
                Status = target.Status,
                Notes = target.Notes,
                CreationTime = target.CreationTime
            };
        }

        public async Task<SalesTargetDto> GetTeamTarget(int teamId)
        {
            // Get current month target for the team
            var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var target = await _salesTargetRepository.GetAll()
                .Include(t => t.SalesTeam)
                .FirstOrDefaultAsync(t => t.SalesTeamId == teamId && t.Period == currentMonth && t.TargetType == "Team");

            if (target == null)
            {
                // Create a default team target
                var team = await _salesTeamRepository.GetAsync(teamId);
                target = new SalesTarget
                {
                    Period = currentMonth,
                    SalesTeamId = teamId,
                    TargetType = "Team",
                    VisitTarget = 100, // Default monthly team visit target
                    LeadTarget = 25,   // Default monthly team lead target
                    RevenueTarget = 250000, // Default monthly team revenue target
                    VisitAchieved = 0,
                    LeadAchieved = 0,
                    RevenueAchieved = 0,
                    Status = "Active",
                    Notes = "Auto-generated monthly team target"
                };

                target = await _salesTargetRepository.InsertAsync(target);
                await CurrentUnitOfWork.SaveChangesAsync();

                // Reload with navigation properties
                target = await _salesTargetRepository.GetAll()
                    .Include(t => t.SalesTeam)
                    .FirstOrDefaultAsync(t => t.Id == target.Id);
            }

            return new SalesTargetDto
            {
                Id = target.Id,
                Period = target.Period,
                SalesTeamId = target.SalesTeamId,
                SalesTeamName = target.SalesTeam?.Name,
                TargetType = target.TargetType,
                VisitTarget = target.VisitTarget,
                LeadTarget = target.LeadTarget,
                RevenueTarget = target.RevenueTarget,
                VisitAchieved = target.VisitAchieved,
                LeadAchieved = target.LeadAchieved,
                RevenueAchieved = target.RevenueAchieved,
                VisitAchievementRate = target.VisitTarget > 0 ? (double)target.VisitAchieved / target.VisitTarget * 100 : 0,
                LeadAchievementRate = target.LeadTarget > 0 ? (double)target.LeadAchieved / target.LeadTarget * 100 : 0,
                RevenueAchievementRate = target.RevenueTarget > 0 ? (double)target.RevenueAchieved / target.RevenueTarget * 100 : 0,
                Status = target.Status,
                Notes = target.Notes,
                CreationTime = target.CreationTime
            };
        }
    }
}