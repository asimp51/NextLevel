using GRC.BCM;
using Abp.Organizations;
using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.BCM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.MRM.Dtos;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
    public class BIDepartmentsAppService : GRCAppServiceBase, IBIDepartmentsAppService
    {
        private readonly IRepository<BIDepartment> _biDepartmentRepository;
        private readonly IRepository<BusinessImpact, int> _lookup_businessImpactRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public BIDepartmentsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<BIDepartment> biDepartmentRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository)
        {
            _biDepartmentRepository = biDepartmentRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public async Task<PagedResultDto<GetBIDepartmentForViewDto>> GetAll(GetAllBIDepartmentsInput input)
        {

            var filteredBIDepartments = _biDepartmentRepository.GetAll()
                        .Include(e => e.BusinessImpactFk)
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.PrimaryUserFk)
                        .Include(e => e.SecondaryUserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.Location.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(input.MinStaffCountFilter != null, e => e.StaffCount >= input.MinStaffCountFilter)
                        .WhereIf(input.MaxStaffCountFilter != null, e => e.StaffCount <= input.MaxStaffCountFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BusinessImpactTitleFilter), e => e.BusinessImpactFk != null && e.BusinessImpactFk.Title == input.BusinessImpactTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.PrimaryUserFk != null && e.PrimaryUserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.SecondaryUserFk != null && e.SecondaryUserFk.Name == input.UserName2Filter);

            var pagedAndFilteredBIDepartments = filteredBIDepartments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biDepartments = from o in pagedAndFilteredBIDepartments
                                join o1 in _lookup_businessImpactRepository.GetAll() on o.BusinessImpactId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                                from s2 in j2.DefaultIfEmpty()

                                join o3 in _lookup_userRepository.GetAll() on o.PrimaryUserId equals o3.Id into j3
                                from s3 in j3.DefaultIfEmpty()

                                join o4 in _lookup_userRepository.GetAll() on o.SecondaryUserId equals o4.Id into j4
                                from s4 in j4.DefaultIfEmpty()

                                select new
                                {

                                    o.Description,
                                    o.Location,
                                    o.StaffCount,
                                    Id = o.Id,
                                    BusinessImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                    OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                    UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                                    UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString()
                                };

            var totalCount = await filteredBIDepartments.CountAsync();

            var dbList = await biDepartments.ToListAsync();
            var results = new List<GetBIDepartmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBIDepartmentForViewDto()
                {
                    BIDepartment = new BIDepartmentDto
                    {

                        Description = o.Description,
                        Location = o.Location,
                        StaffCount = o.StaffCount,
                        Id = o.Id,
                    },
                    BusinessImpactTitle = o.BusinessImpactTitle,
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                    UserName = o.UserName,
                    UserName2 = o.UserName2
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIDepartmentForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Edit)]
        public async Task<GetBIDepartmentForEditOutput> GetBIDepartmentForEdit(int id,int ImpactId)
        {
            var biDepartment = await _biDepartmentRepository.FirstOrDefaultAsync(c=>c.OrganizationUnitId==id && c.BusinessImpactId==ImpactId);

            var output = new GetBIDepartmentForEditOutput { BIDepartment = ObjectMapper.Map<CreateOrEditBIDepartmentDto>(biDepartment) };
            if(output.BIDepartment!=null)
            { 
            if (output.BIDepartment.BusinessImpactId != null)
            {
                var _lookupBusinessImpact = await _lookup_businessImpactRepository.FirstOrDefaultAsync((int)output.BIDepartment.BusinessImpactId);
                output.BusinessImpactTitle = _lookupBusinessImpact?.Title?.ToString();
            }

            if (output.BIDepartment.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.BIDepartment.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.BIDepartment.PrimaryUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.BIDepartment.PrimaryUserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.BIDepartment.SecondaryUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.BIDepartment.SecondaryUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }
            }
            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIDepartmentDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Create)]
        protected virtual async Task Create(CreateOrEditBIDepartmentDto input)
        {
            var biDepartment = ObjectMapper.Map<BIDepartment>(input);

            if (AbpSession.TenantId != null)
            {
                biDepartment.TenantId = (int?)AbpSession.TenantId;
            }

            await _biDepartmentRepository.InsertAsync(biDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Edit)]
        protected virtual async Task Update(CreateOrEditBIDepartmentDto input)
        {
            var biDepartment = await _biDepartmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _biDepartmentRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
        public async Task<List<BIDepartmentBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown()
        {
            return await _lookup_businessImpactRepository.GetAll()
                .Select(businessImpact => new BIDepartmentBusinessImpactLookupTableDto
                {
                    Id = businessImpact.Id,
                    DisplayName = businessImpact == null || businessImpact.Title == null ? "" : businessImpact.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
        public async Task<List<BIDepartmentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new BIDepartmentOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
        public async Task<IEnumerable<Employee>> GetAllUserForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }


            }
            return result;

        }

    }
}