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
    public class SalesTeamsAppService : GRCAppServiceBase, ISalesTeamsAppService
    {
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<User, long> _userRepository;

        public SalesTeamsAppService(
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<User, long> userRepository)
        {
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _userRepository = userRepository;
        }

        public async Task<PagedResultDto<SalesTeamDto>> GetSalesTeams(PagedAndSortedResultRequestDto input)
        {
            var query = _salesTeamRepository.GetAll()
                .Include(t => t.Manager)
                .Include(t => t.SalesTeamMembers)
                .Where(t => t.IsActive);

            var totalCount = await query.CountAsync();

            var teams = await query
                .OrderBy(input.Sorting ?? "Name")
                .PageBy(input)
                .ToListAsync();

            var teamDtos = teams.Select(team => new SalesTeamDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                IsActive = team.IsActive,
                ManagerId = team.ManagerId,
                ManagerName = team.Manager?.FullName,
                MemberCount = team.SalesTeamMembers?.Count ?? 0,
                // CreationTime = team.CreationTime,
                // CreatorUserId = team.CreatorUserId,
                // LastModificationTime = team.LastModificationTime,
                // LastModifierUserId = team.LastModifierUserId
            }).ToList();

            return new PagedResultDto<SalesTeamDto>(totalCount, teamDtos);
        }

        public async Task<SalesTeamDto> GetSalesTeam(int id)
        {
            var team = await _salesTeamRepository.GetAll()
                .Include(t => t.Manager)
                .Include(t => t.SalesTeamMembers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (team == null)
            {
                throw new Abp.UI.UserFriendlyException("Sales team not found");
            }

            return new SalesTeamDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                IsActive = team.IsActive,
                ManagerId = team.ManagerId,
                ManagerName = team.Manager?.FullName,
                MemberCount = team.SalesTeamMembers?.Count ?? 0,
                // CreationTime = team.CreationTime,
                // CreatorUserId = team.CreatorUserId,
                // LastModificationTime = team.LastModificationTime,
                // LastModifierUserId = team.LastModifierUserId
            };
        }

        public async Task<SalesTeamDto> CreateSalesTeam(SalesTeamDto input)
        {
            var team = new SalesTeam
            {
                Name = input.Name,
                Description = input.Description,
                IsActive = input.IsActive,
                ManagerId = input.ManagerId
            };

            var createdTeam = await _salesTeamRepository.InsertAsync(team);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesTeam(createdTeam.Id);
        }

        public async Task<SalesTeamDto> UpdateSalesTeam(SalesTeamDto input)
        {
            var team = await _salesTeamRepository.GetAsync(input.Id);
            
            team.Name = input.Name;
            team.Description = input.Description;
            team.IsActive = input.IsActive;
            team.ManagerId = input.ManagerId;

            await _salesTeamRepository.UpdateAsync(team);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesTeam(input.Id);
        }

        public async Task DeleteSalesTeam(int id)
        {
            var team = await _salesTeamRepository.GetAsync(id);
            
            // Check if team has members
            var hasMember = await _salesTeamMemberRepository.CountAsync(tm => tm.SalesTeamId == id) > 0;
            if (hasMember)
            {
                throw new Abp.UI.UserFriendlyException("Cannot delete team with active members");
            }

            await _salesTeamRepository.DeleteAsync(id);
        }

        public async Task<ListResultDto<SalesTeamDto>> GetSalesTeamsLookup()
        {
            var teams = await _salesTeamRepository.GetAll()
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .Select(t => new SalesTeamDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .ToListAsync();

            return new ListResultDto<SalesTeamDto>(teams);
        }
    }
}