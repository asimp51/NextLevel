using GRC.TrainingManagement;
using GRC.Authorization.Roles;
using GRC.LookUps;
using GRC.Authorization.Users;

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

namespace GRC.TrainingManagement
{
    public class SkillSetRolesAppService : GRCAppServiceBase, ISkillSetRolesAppService
    {
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly ISkillSetRolesExcelExporter _skillSetRolesExcelExporter;
        private readonly IRepository<SkillSet, int> _lookup_skillSetRepository;
        private readonly IRepository<Role, int> _lookup_roleRepository;
        private readonly IRepository<LTDesignation, int> _lookup_ltDesignationRepository;
        private readonly IRepository<User, long> _lookup_userRepository;

        public SkillSetRolesAppService(IRepository<SkillSetRole> skillSetRoleRepository, ISkillSetRolesExcelExporter skillSetRolesExcelExporter, IRepository<SkillSet, int> lookup_skillSetRepository, IRepository<Role, int> lookup_roleRepository, IRepository<LTDesignation, int> lookup_ltDesignationRepository, IRepository<User, long> lookup_userRepository)
        {
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetRolesExcelExporter = skillSetRolesExcelExporter;
            _lookup_skillSetRepository = lookup_skillSetRepository;
            _lookup_roleRepository = lookup_roleRepository;
            _lookup_ltDesignationRepository = lookup_ltDesignationRepository;
            _lookup_userRepository = lookup_userRepository;

        }

        public async Task<PagedResultDto<GetSkillSetRoleForViewDto>> GetAll(GetAllSkillSetRolesInput input)
        {

            var filteredSkillSetRoles = _skillSetRoleRepository.GetAll()
                        .Include(e => e.SkillSetFk)
                        .Include(e => e.RoleFk)
                        .Include(e => e.LTDesignationFk)
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SkillSetTitleFilter), e => e.SkillSetFk != null && e.SkillSetFk.Title == input.SkillSetTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RoleNameFilter), e => e.RoleFk != null && e.RoleFk.Name == input.RoleNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.LTDesignationFk != null && e.LTDesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredSkillSetRoles = filteredSkillSetRoles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSetRoles = from o in pagedAndFilteredSkillSetRoles
                                join o1 in _lookup_skillSetRepository.GetAll() on o.SkillSetId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                join o2 in _lookup_roleRepository.GetAll() on o.RoleId equals o2.Id into j2
                                from s2 in j2.DefaultIfEmpty()

                                join o3 in _lookup_ltDesignationRepository.GetAll() on o.LTDesignationId equals o3.Id into j3
                                from s3 in j3.DefaultIfEmpty()

                                join o4 in _lookup_userRepository.GetAll() on o.UserId equals o4.Id into j4
                                from s4 in j4.DefaultIfEmpty()

                                select new
                                {

                                    Id = o.Id,
                                    SkillSetTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                    RoleName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                    LTDesignationDesignationTitle = s3 == null || s3.DesignationTitle == null ? "" : s3.DesignationTitle.ToString(),
                                    UserName = s4 == null || s4.Name == null ? "" : s4.Name.ToString()
                                };

            var totalCount = await filteredSkillSetRoles.CountAsync();

            var dbList = await skillSetRoles.ToListAsync();
            var results = new List<GetSkillSetRoleForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetRoleForViewDto()
                {
                    SkillSetRole = new SkillSetRoleDto
                    {

                        Id = o.Id,
                    },
                    SkillSetTitle = o.SkillSetTitle,
                    RoleName = o.RoleName,
                    LTDesignationDesignationTitle = o.LTDesignationDesignationTitle,
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetRoleForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillSetRoleForViewDto> GetSkillSetRoleForView(int id)
        {
            var skillSetRole = await _skillSetRoleRepository.GetAsync(id);

            var output = new GetSkillSetRoleForViewDto { SkillSetRole = ObjectMapper.Map<SkillSetRoleDto>(skillSetRole) };

            if (output.SkillSetRole.SkillSetId != null)
            {
                var _lookupSkillSet = await _lookup_skillSetRepository.FirstOrDefaultAsync((int)output.SkillSetRole.SkillSetId);
                output.SkillSetTitle = _lookupSkillSet?.Title?.ToString();
            }

            if (output.SkillSetRole.RoleId != null)
            {
                var _lookupRole = await _lookup_roleRepository.FirstOrDefaultAsync((int)output.SkillSetRole.RoleId);
                output.RoleName = _lookupRole?.Name?.ToString();
            }

            if (output.SkillSetRole.LTDesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.SkillSetRole.LTDesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

            if (output.SkillSetRole.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SkillSetRole.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task<GetSkillSetRoleForEditOutput> GetSkillSetRoleForEdit(EntityDto input)
        {
            var skillSetRole = await _skillSetRoleRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetRoleForEditOutput { SkillSetRole = ObjectMapper.Map<CreateOrEditSkillSetRoleDto>(skillSetRole) };

            if (output.SkillSetRole.SkillSetId != null)
            {
                var _lookupSkillSet = await _lookup_skillSetRepository.FirstOrDefaultAsync((int)output.SkillSetRole.SkillSetId);
                output.SkillSetTitle = _lookupSkillSet?.Title?.ToString();
            }

            if (output.SkillSetRole.RoleId != null)
            {
                var _lookupRole = await _lookup_roleRepository.FirstOrDefaultAsync((int)output.SkillSetRole.RoleId);
                output.RoleName = _lookupRole?.Name?.ToString();
            }

            if (output.SkillSetRole.LTDesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.SkillSetRole.LTDesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

            if (output.SkillSetRole.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SkillSetRole.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillSetRoleDto input)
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

        protected virtual async Task Create(CreateOrEditSkillSetRoleDto input)
        {
            var skillSetRole = ObjectMapper.Map<SkillSetRole>(input);

            if (AbpSession.TenantId != null)
            {
                skillSetRole.TenantId = (int?)AbpSession.TenantId;
            }

            await _skillSetRoleRepository.InsertAsync(skillSetRole);

        }

        protected virtual async Task Update(CreateOrEditSkillSetRoleDto input)
        {
            var skillSetRole = await _skillSetRoleRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillSetRole);

        }

        public async Task Delete(EntityDto input)
        {
            await _skillSetRoleRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSkillSetRolesToExcel(GetAllSkillSetRolesForExcelInput input)
        {

            var filteredSkillSetRoles = _skillSetRoleRepository.GetAll()
                        .Include(e => e.SkillSetFk)
                        .Include(e => e.RoleFk)
                        .Include(e => e.LTDesignationFk)
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SkillSetTitleFilter), e => e.SkillSetFk != null && e.SkillSetFk.Title == input.SkillSetTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RoleNameFilter), e => e.RoleFk != null && e.RoleFk.Name == input.RoleNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.LTDesignationFk != null && e.LTDesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var query = (from o in filteredSkillSetRoles
                         join o1 in _lookup_skillSetRepository.GetAll() on o.SkillSetId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_roleRepository.GetAll() on o.RoleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         join o3 in _lookup_ltDesignationRepository.GetAll() on o.LTDesignationId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()

                         join o4 in _lookup_userRepository.GetAll() on o.UserId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()

                         select new GetSkillSetRoleForViewDto()
                         {
                             SkillSetRole = new SkillSetRoleDto
                             {
                                 Id = o.Id
                             },
                             SkillSetTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                             RoleName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                             LTDesignationDesignationTitle = s3 == null || s3.DesignationTitle == null ? "" : s3.DesignationTitle.ToString(),
                             UserName = s4 == null || s4.Name == null ? "" : s4.Name.ToString()
                         });

            var skillSetRoleListDtos = await query.ToListAsync();

            return _skillSetRolesExcelExporter.ExportToFile(skillSetRoleListDtos);
        }

        public async Task<List<SkillSetRoleSkillSetLookupTableDto>> GetAllSkillSetForTableDropdown()
        {
            return await _lookup_skillSetRepository.GetAll()
                .Select(skillSet => new SkillSetRoleSkillSetLookupTableDto
                {
                    Id = skillSet.Id,
                    DisplayName = skillSet == null || skillSet.Title == null ? "" : skillSet.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<SkillSetRoleRoleLookupTableDto>> GetAllRoleForTableDropdown()
        {
            return await _lookup_roleRepository.GetAll()
                .Select(role => new SkillSetRoleRoleLookupTableDto
                {
                    Id = role.Id,
                    DisplayName = role == null || role.Name == null ? "" : role.Name.ToString()
                }).ToListAsync();
        }

        public async Task<List<SkillSetRoleLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown()
        {
            return await _lookup_ltDesignationRepository.GetAll()
                .Select(ltDesignation => new SkillSetRoleLTDesignationLookupTableDto
                {
                    Id = ltDesignation.Id,
                    DisplayName = ltDesignation == null || ltDesignation.DesignationTitle == null ? "" : ltDesignation.DesignationTitle.ToString()
                }).ToListAsync();
        }

        public async Task<List<SkillSetRoleUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SkillSetRoleUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}