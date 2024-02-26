using Abp.Organizations;
using GRC.InternalAudit;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.InternalAudit
{
    [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments)]
    public class InternalAuditActivityDepartmentsAppService : GRCAppServiceBase, IInternalAuditActivityDepartmentsAppService
    {
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        private readonly IInternalAuditActivityDepartmentsExcelExporter _internalAuditActivityDepartmentsExcelExporter;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<InternalAuditActivity, int> _lookup_internalAuditActivityRepository;

        public InternalAuditActivityDepartmentsAppService(IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository, IInternalAuditActivityDepartmentsExcelExporter internalAuditActivityDepartmentsExcelExporter, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<InternalAuditActivity, int> lookup_internalAuditActivityRepository)
        {
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _internalAuditActivityDepartmentsExcelExporter = internalAuditActivityDepartmentsExcelExporter;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_internalAuditActivityRepository = lookup_internalAuditActivityRepository;

        }

        public async Task<PagedResultDto<GetInternalAuditActivityDepartmentForViewDto>> GetAll(GetAllInternalAuditActivityDepartmentsInput input)
        {

            var filteredInternalAuditActivityDepartments = _internalAuditActivityDepartmentRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.InternalAuditActivityFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditActivityDescriptionFilter), e => e.InternalAuditActivityFk != null && e.InternalAuditActivityFk.Description == input.InternalAuditActivityDescriptionFilter);

            var pagedAndFilteredInternalAuditActivityDepartments = filteredInternalAuditActivityDepartments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var internalAuditActivityDepartments = from o in pagedAndFilteredInternalAuditActivityDepartments
                                                   join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                                   from s1 in j1.DefaultIfEmpty()

                                                   join o2 in _lookup_internalAuditActivityRepository.GetAll() on o.InternalAuditActivityId equals o2.Id into j2
                                                   from s2 in j2.DefaultIfEmpty()

                                                   select new
                                                   {

                                                       Id = o.Id,
                                                       OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                                       InternalAuditActivityDescription = s2 == null || s2.Description == null ? "" : s2.Description.ToString()
                                                   };

            var totalCount = await filteredInternalAuditActivityDepartments.CountAsync();

            var dbList = await internalAuditActivityDepartments.ToListAsync();
            var results = new List<GetInternalAuditActivityDepartmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetInternalAuditActivityDepartmentForViewDto()
                {
                    InternalAuditActivityDepartment = new InternalAuditActivityDepartmentDto
                    {

                        Id = o.Id,
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                    InternalAuditActivityDescription = o.InternalAuditActivityDescription
                };

                results.Add(res);
            }

            return new PagedResultDto<GetInternalAuditActivityDepartmentForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetInternalAuditActivityDepartmentForViewDto> GetInternalAuditActivityDepartmentForView(int id)
        {
            var internalAuditActivityDepartment = await _internalAuditActivityDepartmentRepository.GetAsync(id);

            var output = new GetInternalAuditActivityDepartmentForViewDto { InternalAuditActivityDepartment = ObjectMapper.Map<InternalAuditActivityDepartmentDto>(internalAuditActivityDepartment) };

            if (output.InternalAuditActivityDepartment.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.InternalAuditActivityDepartment.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.InternalAuditActivityDepartment.InternalAuditActivityId != null)
            {
                var _lookupInternalAuditActivity = await _lookup_internalAuditActivityRepository.FirstOrDefaultAsync((int)output.InternalAuditActivityDepartment.InternalAuditActivityId);
                output.InternalAuditActivityDescription = _lookupInternalAuditActivity?.Description?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments_Edit)]
        public async Task<GetInternalAuditActivityDepartmentForEditOutput> GetInternalAuditActivityDepartmentForEdit(EntityDto input)
        {
            var internalAuditActivityDepartment = await _internalAuditActivityDepartmentRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInternalAuditActivityDepartmentForEditOutput { InternalAuditActivityDepartment = ObjectMapper.Map<CreateOrEditInternalAuditActivityDepartmentDto>(internalAuditActivityDepartment) };

            if (output.InternalAuditActivityDepartment.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.InternalAuditActivityDepartment.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.InternalAuditActivityDepartment.InternalAuditActivityId != null)
            {
                var _lookupInternalAuditActivity = await _lookup_internalAuditActivityRepository.FirstOrDefaultAsync((int)output.InternalAuditActivityDepartment.InternalAuditActivityId);
                output.InternalAuditActivityDescription = _lookupInternalAuditActivity?.Description?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInternalAuditActivityDepartmentDto input)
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

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments_Create)]
        protected virtual async Task Create(CreateOrEditInternalAuditActivityDepartmentDto input)
        {
            var internalAuditActivityDepartment = ObjectMapper.Map<InternalAuditActivityDepartment>(input);

           

            await _internalAuditActivityDepartmentRepository.InsertAsync(internalAuditActivityDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments_Edit)]
        protected virtual async Task Update(CreateOrEditInternalAuditActivityDepartmentDto input)
        {
            var internalAuditActivityDepartment = await _internalAuditActivityDepartmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, internalAuditActivityDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _internalAuditActivityDepartmentRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetInternalAuditActivityDepartmentsToExcel(GetAllInternalAuditActivityDepartmentsForExcelInput input)
        {

            var filteredInternalAuditActivityDepartments = _internalAuditActivityDepartmentRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.InternalAuditActivityFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditActivityDescriptionFilter), e => e.InternalAuditActivityFk != null && e.InternalAuditActivityFk.Description == input.InternalAuditActivityDescriptionFilter);

            var query = (from o in filteredInternalAuditActivityDepartments
                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_internalAuditActivityRepository.GetAll() on o.InternalAuditActivityId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetInternalAuditActivityDepartmentForViewDto()
                         {
                             InternalAuditActivityDepartment = new InternalAuditActivityDepartmentDto
                             {
                                 Id = o.Id
                             },
                             OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                             InternalAuditActivityDescription = s2 == null || s2.Description == null ? "" : s2.Description.ToString()
                         });

            var internalAuditActivityDepartmentListDtos = await query.ToListAsync();

            return _internalAuditActivityDepartmentsExcelExporter.ExportToFile(internalAuditActivityDepartmentListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments)]
        public async Task<List<InternalAuditActivityDepartmentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new InternalAuditActivityDepartmentOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments)]
        public async Task<List<InternalAuditActivityDepartmentInternalAuditActivityLookupTableDto>> GetAllInternalAuditActivityForTableDropdown()
        {
            return await _lookup_internalAuditActivityRepository.GetAll()
                .Select(internalAuditActivity => new InternalAuditActivityDepartmentInternalAuditActivityLookupTableDto
                {
                    Id = internalAuditActivity.Id,
                    DisplayName = internalAuditActivity == null || internalAuditActivity.Description == null ? "" : internalAuditActivity.Description.ToString()
                }).ToListAsync();
        }

    }
}