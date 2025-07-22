//using System.Linq;
//using System.Threading.Tasks;
//using System.Linq.Dynamic.Core;
//using Abp.Application.Services.Dto;
//using Abp.Domain.Repositories;
//using Abp.Linq.Extensions;
//using Microsoft.EntityFrameworkCore;
//using GRC.SalesVisitManager.Dto;
//using GRC.Authorization.Users;

//namespace GRC.SalesVisitManager
//{
//    public class SalesTeamMembersAppService : GRCAppServiceBase, ISalesUsersAppService
//    {
//        private readonly IRepository<User, long> _userRepository;
//        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
//        private readonly IRepository<SalesTeam> _salesTeamRepository;

//        public SalesTeamMembersAppService(
//            IRepository<User, long> userRepository,
//            IRepository<SalesTeamMember> salesTeamMemberRepository,
//            IRepository<SalesTeam> salesTeamRepository)
//        {
//            _userRepository = userRepository;
//            _salesTeamMemberRepository = salesTeamMemberRepository;
//            _salesTeamRepository = salesTeamRepository;
//        }

//        public async Task<PagedResultDto<SalesUserDto>> GetSalesUsers(PagedAndSortedResultRequestDto input)
//        {
//            var query = from user in _userRepository.GetAll()
//                        join teamMember in _salesTeamMemberRepository.GetAll() on user.Id equals teamMember.UserId into teamJoin
//                        from teamMember in teamJoin.DefaultIfEmpty()
//                        join team in _salesTeamRepository.GetAll() on teamMember.SalesTeamId equals team.Id into teamNameJoin
//                        from team in teamNameJoin.DefaultIfEmpty()
//                        where user.IsActive
//                        select new { User = user, TeamMember = teamMember, Team = team };

//            var totalCount = await query.CountAsync();

//            var users = await query
//                .OrderBy(input.Sorting ?? "User.Name")
//                .PageBy(input)
//                .ToListAsync();

//            var userDtos = users.Select(item => new SalesUserDto
//            {
//                Id = item.User.Id,
//                UserName = item.User.UserName,
//                Name = item.User.Name,
//                Surname = item.User.Surname,
//                EmailAddress = item.User.EmailAddress,
//                PhoneNumber = item.User.PhoneNumber,
//                IsActive = item.User.IsActive,
//                LastLoginTime = item.User.LastLoginTime,
//                SalesTeamId = item.TeamMember?.SalesTeamId,
//                SalesTeamName = item.Team?.Name,
//                Role = item.TeamMember?.Role ?? "Member"
//            }).ToList();

//            return new PagedResultDto<SalesUserDto>(totalCount, userDtos);
//        }

//        public async Task<SalesUserDto> GetSalesUser(int id)
//        {
//            var query = from user in _userRepository.GetAll()
//                        join teamMember in _salesTeamMemberRepository.GetAll() on user.Id equals teamMember.UserId into teamJoin
//                        from teamMember in teamJoin.DefaultIfEmpty()
//                        join team in _salesTeamRepository.GetAll() on teamMember.SalesTeamId equals team.Id into teamNameJoin
//                        from team in teamNameJoin.DefaultIfEmpty()
//                        where user.Id == id
//                        select new { User = user, TeamMember = teamMember, Team = team };

//            var result = await query.FirstOrDefaultAsync();
            
//            if (result == null)
//            {
//                throw new Abp.UI.UserFriendlyException("User not found");
//            }

//            return new SalesUserDto
//            {
//                Id = result.User.Id,
//                UserName = result.User.UserName,
//                Name = result.User.Name,
//                Surname = result.User.Surname,
//                EmailAddress = result.User.EmailAddress,
//                PhoneNumber = result.User.PhoneNumber,
//                IsActive = result.User.IsActive,
//                LastLoginTime = result.User.LastLoginTime,
//                SalesTeamId = result.TeamMember?.SalesTeamId,
//                SalesTeamName = result.Team?.Name,
//                Role = result.TeamMember?.Role ?? "Member"
//            };
//        }

//        public async Task<SalesUserDto> CreateSalesUser(SalesUserDto input)
//        {
//            // This method would typically create a new user, but since users are managed 
//            // by ABP's user management system, we'll just assign them to teams
//            throw new Abp.UI.UserFriendlyException("Users should be created through the User Management system");
//        }

//        public async Task<SalesUserDto> UpdateSalesUser(SalesUserDto input)
//        {
//            // Update team membership
//            var existingMembership = await _salesTeamMemberRepository.FirstOrDefaultAsync(tm => tm.UserId == input.Id);
            
//            if (input.SalesTeamId.HasValue)
//            {
//                if (existingMembership != null)
//                {
//                    existingMembership.SalesTeamId = input.SalesTeamId.Value;
//                    existingMembership.Role = input.Role;
//                    await _salesTeamMemberRepository.UpdateAsync(existingMembership);
//                }
//                else
//                {
//                    var newMembership = new SalesTeamMember
//                    {
//                        UserId = input.Id,
//                        SalesTeamId = input.SalesTeamId.Value,
//                        Role = input.Role
//                    };
//                    await _salesTeamMemberRepository.InsertAsync(newMembership);
//                }
//            }
//            else if (existingMembership != null)
//            {
//                await _salesTeamMemberRepository.DeleteAsync(existingMembership);
//            }

//            await CurrentUnitOfWork.SaveChangesAsync();
//            return await GetSalesUser((int)input.Id);
//        }

//        public async Task DeleteSalesUser(int id)
//        {
//            // Remove from sales teams instead of deleting the user
//            var teamMembership = await _salesTeamMemberRepository.FirstOrDefaultAsync(tm => tm.UserId == id);
//            if (teamMembership != null)
//            {
//                await _salesTeamMemberRepository.DeleteAsync(teamMembership);
//            }
//        }

//        public async Task<ListResultDto<SalesUserDto>> GetSalesUsersLookup()
//        {
//            var query = from user in _userRepository.GetAll()
//                        where user.IsActive
//                        select new SalesUserDto
//                        {
//                            Id = user.Id,
//                            UserName = user.UserName,
//                            Name = user.Name,
//                            Surname = user.Surname,
//                            EmailAddress = user.EmailAddress
//                        };

//            var users = await query.OrderBy(u => u.Name).ToListAsync();
//            return new ListResultDto<SalesUserDto>(users);
//        }
//    }
//}