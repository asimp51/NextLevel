using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.Authorization.Roles;
using NPOI.SS.Formula.Functions;
using GRC.LookUps;
using Abp.Zero.Configuration;
using GRC.Authorization.Users.Dto;
using Abp.Authorization.Users;
using Microsoft.AspNetCore.Identity;
using NUglify.Helpers;
using GRC.LookUps.Dtos;
using GRC.Organizations.Dto;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsAppService : GRCAppServiceBase, ITrainingsAppService
    {
        private readonly IRepository<Training> _trainingRepository;
        private readonly ITrainingsExcelExporter _trainingsExcelExporter;
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly IRepository<SkillSet> _skillSetRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;
        private readonly IRepository<LTDesignation> _ltDesignationRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<TrainingRegister> _trainingRegisterRepository;

        public TrainingsAppService(IRepository<TrainingRegister> trainingRegisterRepository,IRepository<UserRole, long> userRoleRepository,IRepository<LTDesignation> ltDesignationRepository,IRepository<SkillSetTraining> skillSetTrainingRepository, IRepository<Role> roleRepository, IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<User, long> lookup_userRepository,IRepository<SkillSet> skillSetRepository,IRepository<SkillSetRole> skillSetRoleRepository,IRepository<Training> trainingRepository, ITrainingsExcelExporter trainingsExcelExporter)
        {
            _trainingRepository = trainingRepository;
            _trainingsExcelExporter = trainingsExcelExporter;
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetRepository = skillSetRepository;
            _lookup_userRepository = lookup_userRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _roleRepository = roleRepository;
            _skillSetTrainingRepository = skillSetTrainingRepository;
            _ltDesignationRepository = ltDesignationRepository;
            _userRoleRepository = userRoleRepository;
            _trainingRegisterRepository = trainingRegisterRepository;
        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings
                            let DesignationCount = (from sr in _skillSetRoleRepository.GetAll() 
                                             where sr.TrainingId == o.Id
                                             select sr.LTDesignationId).Distinct().Count()
                            let PersonnelCount = (from sr in _skillSetRoleRepository.GetAll() 
                                                  where sr.TrainingId == o.Id
                                                  select sr.UserId).Count()
                            select new
                            {

                                o.Title,
                                o.Description,
                                Id = o.Id,
                                o.TrainingProvider,
                                o.ExpiryNo,
                                o.ExpiryFrequency,
                                DesignationCount= DesignationCount,
                                PersonnelCount =PersonnelCount,
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        ExpiryNo = o.ExpiryNo,

                    },
                    DesignationCount = o.DesignationCount,//o.SkillSetRole.GroupBy(c => new { c.LTDesignationId }).Count(),
                    PersonnelCount = o.PersonnelCount,
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<UserListDto>> GetAllPersonnel(GetUsersInput input)
        {

            var query = GetUsersFilteredQuery(input);

            var userCount = await query.CountAsync();
            //(from ss in _skillSetRoleRepository.GetAll()
            //             join u in query on ss.UserId equals u.Id
            //             select u).Distinct().Count();//

            var users = await query
                .OrderBy(input.Sorting)
                .PageBy(input)
                .ToListAsync();

                var userListDtos = ObjectMapper.Map<List<UserListDto>>(users);
            //   await FillRoleNames(userListDtos);
            userListDtos = (from u in userListDtos
                            join ss in _skillSetRoleRepository.GetAll() on u.Id equals ss.UserId into j1
                            from s1 in j1.DefaultIfEmpty()

                            let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                                 where sr.UserId == u.Id
                                                 select sr).ToList() //remvoce the distinct for testing purpose

                            select new UserListDto
                            {
                                Id = u.Id,
                                UserName = u.UserName,
                                Name = u.FullName,
                                Department = u.OrganizationUnitFk.DisplayName,
                                Designation = u.LTDesignationFk.DesignationTitle,
                                //    Roles= u.Roles,
                                TrainingCount = TrainingCount.DistinctBy(c => c.TrainingId).Count()
                            }).ToList();
            

            return new PagedResultDto<UserListDto>(
                userCount,
                userListDtos.DistinctBy(c=>c.Id).ToList()
                );

        }


        public async Task<PagedResultDto<GetLTDesignationForViewDto>> GetAllDesignation(GetAllLTDesignationsInput input)
        {

            var filteredLTDesignations = _ltDesignationRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DesignationTitle.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DesignationTitleFilter), e => e.DesignationTitle == input.DesignationTitleFilter);

            var pagedAndFilteredLTDesignations = filteredLTDesignations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var DesignationListDtos = ObjectMapper.Map<List<LTDesignationDto>>(pagedAndFilteredLTDesignations);

            var ltDesignations = (from o in DesignationListDtos
                                  join ss in _skillSetRoleRepository.GetAll() on o.Id equals ss.LTDesignationId into j2
                                 from s2 in j2.DefaultIfEmpty()
                                
                                 let DCount = (from sr in _skillSetRoleRepository.GetAll()
                                                  // join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                              where sr.LTDesignationId == o.Id
                                              select sr).ToList()
                                 //let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                 //                     where sr.LTDesignationId == o.Id
                                 //                     select sr).ToList()
                                 select new GetLTDesignationForViewDto()
                                 {
                                     LTDesignation = new LTDesignationDto
                                     {
                                         DesignationTitle = o.DesignationTitle,
                                         Id = o.Id
                                     },
                                     SkillSetRoles = ObjectMapper.Map<List<SkillSetRoleDto>>(DCount),
  
                                     PersonnelCount = DCount.DistinctBy(c => c.UserId).Count(),

                                     TrainingCount = DCount.DistinctBy(c => c.TrainingId).Count(),
                                 }).ToList();

            var totalCount = await filteredLTDesignations.CountAsync();

            return new PagedResultDto<GetLTDesignationForViewDto>(
                totalCount,
                 ltDesignations.DistinctBy(c => c.LTDesignation.Id).ToList()
            );

        }

        //public async Task<PagedResultDto<GetDepartmentForViewDto>> GetAllDepartment(GetAllDepartmentInput input)
        //{

        //    var organizationUnits = await _organizationUnitRepository.GetAllListAsync();
        //    //this section need to fixed
        //    Dictionary<long?, int> PersonnelCounts = new Dictionary<long?, int>();
        //    Dictionary<long, int>  TrainingCounts = new Dictionary<long, int>();
        //    if (organizationUnits.Count() != 0)
        //    {
        //        var organizationUnits = await _organizationUnitRepository.GetAllListAsync();
        //        //this section need to fixed
        //        Dictionary<long?, int> organizationUnitMemberCounts = new Dictionary<long?, int>();
        //        Dictionary<long, int> organizationUnitRoleCounts = new Dictionary<long, int>();
        //        if (organizationUnits.Count() != 0)
        //        {
        //            organizationUnitMemberCounts = await _userRepository.GetAll()
        //                .GroupBy(x => x.OrganizationUnitId)
        //                .Select(groupedUsers => new
        //                {
        //                    organizationUnitId = groupedUsers.Key,
        //                    count = groupedUsers.Count()
        //                }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

        //            organizationUnitRoleCounts = await _organizationUnitRoleRepository.GetAll()
        //               .GroupBy(x => x.OrganizationUnitId)
        //               .Select(groupedRoles => new
        //               {
        //                   organizationUnitId = groupedRoles.Key,
        //                   count = groupedRoles.Count()
        //               }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);
        //        }
        //        return new ListResultDto<OrganizationUnitDto>(
        //            organizationUnits.Select(ou =>
        //            {
        //                var organizationUnitDto = ObjectMapper.Map<OrganizationUnitDto>(ou);
        //                organizationUnitDto.MemberCount = organizationUnitMemberCounts.ContainsKey(ou.Id) ? organizationUnitMemberCounts[ou.Id] : 0;
        //                organizationUnitDto.RoleCount = organizationUnitRoleCounts.ContainsKey(ou.Id) ? organizationUnitRoleCounts[ou.Id] : 0;
        //                return organizationUnitDto;
        //            }).ToList());
        //    }
        //}


        public async Task<dynamic> GetTrainingList(int id)
        {
            var skillSets = from o in _skillSetRepository.GetAll()
                            join o1 in _skillSetTrainingRepository.GetAll() on o.Id equals o1.SkillSetId
                            join o2 in _skillSetRoleRepository.GetAll() on o.Id equals o2.SkillSetId
                            join o3 in _lookup_userRepository.GetAll() on o2.UserId equals o3.Id
                            join o5 in _trainingRepository.GetAll() on o1.TrainingId equals o5.Id
                            join o8 in _trainingRegisterRepository.GetAll() on o5.Id equals o8.TrainingId into j8
                            from s8 in j8.DefaultIfEmpty()
                            join o6 in _organizationUnitRepository.GetAll() on o3.OrganizationUnitId equals o6.Id
                            join o7 in _ltDesignationRepository.GetAll() on o2.LTDesignationId equals o7.Id
                            //let UserRole=  RoleManager.GetRoleByIdAsync(o3.Id)
            where o3.Id== id
                            select new
                            {
                              SkillSetTitle=  o.Title,
                                o.Target,
                                o2.SkillSetId,
                                o1.IsRequired,

                                o3.FullName,
                              TrainingTitle=  o5.Title,
                                DepartmentName = o6.DisplayName,
                                o7.DesignationTitle,
                                Id = o.Id,
                                UserId = o3.Id,
                                o.CompetencyMatrixId,
                                //    CategoryName = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                TrainingCount = o.SkillSetTrainings.Count,
                         
                                //    CreatorName = o3 == null || o3.FullName == null ? "" : s3.FullName.ToString(),
                                //     ModifierName = s4 == null || s4.FullName == null ? "" : s4.FullName.ToString(),


                            };


            var dbList = skillSets.DistinctBy(m => new { m.SkillSetTitle, m.TrainingTitle }).ToList();
            var results = new List<GetTrainingForViewDto>();

            foreach (var item in dbList.GroupBy(c=>c.SkillSetTitle))
            {

                var res = new GetTrainingForViewDto()
                {
                    SkillSet = item.Key,
                    Trainings = new List<TrainingDto>()
                };
                          foreach (var o in item)
                       {
                    var Training = new TrainingDto
                    {

                        Target = o.Target,
                        IsRequired = o.IsRequired,
                        FullName = o.FullName,
                        SkillsetTitle = o.SkillSetTitle,
                        TrainingTitle = o.TrainingTitle,
                        DepartmentName = o.DepartmentName,
                        Designation = o.DesignationTitle,
                        Id = o.Id,
                        UserId = o.UserId,
                        //o.CompetencyMatrixId,
                        ////    CategoryName = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                        //TrainingCount = o.SkillSetTrainings.Count,
                        //o.CreationTime,
                        //o.CreatorUserId,
                        //o.LastModificationTime,
                        //o.LastModifierUserId,
                    };
                    res.Trainings.Add(Training);
                 }
                results.Add(res);

            }
            return results;


        }

    

        public async Task<GetTrainingForViewDto> GetTrainingForView(int id)
        {
            var training = await _trainingRepository.GetAsync(id);

            var output = new GetTrainingForViewDto { Training = ObjectMapper.Map<TrainingDto>(training) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        public async Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingForEditOutput { Training = ObjectMapper.Map<CreateOrEditTrainingDto>(training) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTrainingDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Trainings_Create)]
        protected virtual async Task Create(CreateOrEditTrainingDto input)
        {
            var training = ObjectMapper.Map<Training>(input);

            if (AbpSession.TenantId != null)
            {
                training.TenantId = (int?)AbpSession.TenantId;
            }

            await _trainingRepository.InsertAsync(training);

        }


        private IQueryable<User> GetUsersFilteredQuery(IGetUsersInput input)
        {
            var query = UserManager.Users
                .Include(e => e.LTDesignationFk)
                .Include(e => e.OrganizationUnitFK)
                .WhereIf(input.Role.HasValue, u => u.Roles.Any(r => r.RoleId == input.Role.Value))
                .WhereIf(input.OnlyLockedUsers, u => u.LockoutEndDateUtc.HasValue && u.LockoutEndDateUtc.Value > DateTime.UtcNow)
                .WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                    u =>
                        u.FullName.Contains(input.Filter) ||
                        u.LTDesignationFk.DesignationTitle.Contains(input.Filter) ||
                        u.OrganizationUnitFK.DisplayName.Contains(input.Filter)
                );

         
                //query = from user in query
                //        let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                //                             where sr.UserId == user.Id
                //                             select sr.UserId).Count()
                //        select new
                //        {
                //            user,
                //            TrainingCount
                //        };


            return query;
        }

        private async Task FillRoleNames(IReadOnlyCollection<UserListDto> userListDtos)
        {
            /* This method is optimized to fill role names to given list. */
            var userIds = userListDtos.Select(u => u.Id);

            var userRoles = await _userRoleRepository.GetAll()
                .Where(userRole => userIds.Contains(userRole.UserId))
                .Select(userRole => userRole).ToListAsync();

            var distinctRoleIds = userRoles.Select(userRole => userRole.RoleId).Distinct();

            foreach (var user in userListDtos)
            {
                var rolesOfUser = userRoles.Where(userRole => userRole.UserId == user.Id).ToList();
                user.Roles = ObjectMapper.Map<List<UserListRoleDto>>(rolesOfUser);
            }

            var roleNames = new Dictionary<int, string>();
            foreach (var roleId in distinctRoleIds)
            {
                var role = await RoleManager.FindByIdAsync(roleId.ToString());
                if (role != null)
                {
                    roleNames[roleId] = role.DisplayName;
                }
            }

            foreach (var userListDto in userListDtos)
            {
                foreach (var userListRoleDto in userListDto.Roles)
                {
                    if (roleNames.ContainsKey(userListRoleDto.RoleId))
                    {
                        userListRoleDto.RoleName = roleNames[userListRoleDto.RoleId];
                    }
                }

                userListDto.Roles = userListDto.Roles.Where(r => r.RoleName != null).OrderBy(r => r.RoleName).ToList();
            }
        }


        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        protected virtual async Task Update(CreateOrEditTrainingDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, training);

        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _trainingRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredTrainings
                         select new GetTrainingForViewDto()
                         {
                             Training = new TrainingDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var trainingListDtos = await query.ToListAsync();

            return _trainingsExcelExporter.ExportToFile(trainingListDtos);
        }

    //    public static IEnumerable<TSource> DistinctBy<TSource, TKey>
    //(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    //    {
    //        HashSet<TKey> seenKeys = new HashSet<TKey>();
    //        foreach (TSource element in source)
    //        {
    //            if (seenKeys.Add(keySelector(element)))
    //            {
    //                yield return element;
    //            }
    //        }
    //    }

    }

}