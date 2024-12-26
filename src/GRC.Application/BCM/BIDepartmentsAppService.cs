using GRC.BCM;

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

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
    public class BIDepartmentsAppService : GRCAppServiceBase, IBIDepartmentsAppService
    {
        private readonly IRepository<BIDepartment> _biDepartmentRepository;
        private readonly IRepository<BusinessImpact, int> _lookup_businessImpactRepository;

        public BIDepartmentsAppService(IRepository<BIDepartment> biDepartmentRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository)
        {
            _biDepartmentRepository = biDepartmentRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;

        }

        public async Task<PagedResultDto<GetBIDepartmentForViewDto>> GetAll(GetAllBIDepartmentsInput input)
        {

            var filteredBIDepartments = _biDepartmentRepository.GetAll()
                        .Include(e => e.BusinessImpactFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Department.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DepartmentFilter), e => e.Department == input.DepartmentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BusinessImpactTitleFilter), e => e.BusinessImpactFk != null && e.BusinessImpactFk.Title == input.BusinessImpactTitleFilter);

            var pagedAndFilteredBIDepartments = filteredBIDepartments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biDepartments = from o in pagedAndFilteredBIDepartments
                                join o1 in _lookup_businessImpactRepository.GetAll() on o.BusinessImpactId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                select new
                                {

                                    o.Department,
                                    Id = o.Id,
                                    BusinessImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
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

                        Department = o.Department,
                        Id = o.Id,
                    },
                    BusinessImpactTitle = o.BusinessImpactTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIDepartmentForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Edit)]
        public async Task<GetBIDepartmentForEditOutput> GetBIDepartmentForEdit(EntityDto input)
        {
            var biDepartment = await _biDepartmentRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBIDepartmentForEditOutput { BIDepartment = ObjectMapper.Map<CreateOrEditBIDepartmentDto>(biDepartment) };

            if (output.BIDepartment.BusinessImpactId != null)
            {
                var _lookupBusinessImpact = await _lookup_businessImpactRepository.FirstOrDefaultAsync((int)output.BIDepartment.BusinessImpactId);
                output.BusinessImpactTitle = _lookupBusinessImpact?.Title?.ToString();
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

    }
}