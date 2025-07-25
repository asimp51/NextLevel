using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.RiskManagement
{
    [AbpAuthorize(AppPermissions.Pages_ERMAssessments)]
    public class ERMAssessmentsAppService : GRCAppServiceBase, IERMAssessmentsAppService
    {
        private readonly IRepository<ERMAssessment> _ermAssessmentRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;

        public ERMAssessmentsAppService(IRepository<ERMAssessment> ermAssessmentRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _ermAssessmentRepository = ermAssessmentRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;

        }

        public async Task<PagedResultDto<GetERMAssessmentForViewDto>> GetAll(GetAllERMAssessmentsInput input)
        {

            var filteredERMAssessments = _ermAssessmentRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Team.Contains(input.Filter) || e.Notes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TeamFilter), e => e.Team == input.TeamFilter)
                        .WhereIf(input.MinImmatureFilter != null, e => e.Immature >= input.MinImmatureFilter)
                        .WhereIf(input.MaxImmatureFilter != null, e => e.Immature <= input.MaxImmatureFilter)
                        .WhereIf(input.MinOptimisedFilter != null, e => e.Optimised >= input.MinOptimisedFilter)
                        .WhereIf(input.MaxOptimisedFilter != null, e => e.Optimised <= input.MaxOptimisedFilter)
                        .WhereIf(input.MinManagedFilter != null, e => e.Managed >= input.MinManagedFilter)
                        .WhereIf(input.MaxManagedFilter != null, e => e.Managed <= input.MaxManagedFilter)
                        .WhereIf(input.MinPerformedFilter != null, e => e.Performed >= input.MinPerformedFilter)
                        .WhereIf(input.MaxPerformedFilter != null, e => e.Performed <= input.MaxPerformedFilter)
                        .WhereIf(input.MinAwareFilter != null, e => e.Aware >= input.MinAwareFilter)
                        .WhereIf(input.MaxAwareFilter != null, e => e.Aware <= input.MaxAwareFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var pagedAndFilteredERMAssessments = filteredERMAssessments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var ermAssessments = from o in pagedAndFilteredERMAssessments
                                 join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 select new
                                 {

                                     o.Title,
                                     o.Team,
                                     o.Immature,
                                     o.Optimised,
                                     o.Managed,
                                     o.Performed,
                                     o.Aware,
                                     o.Notes,
                                     Id = o.Id,
                                     OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
                                 };

            var totalCount = await filteredERMAssessments.CountAsync();

            var dbList = await ermAssessments.ToListAsync();
            var results = new List<GetERMAssessmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetERMAssessmentForViewDto()
                {
                    ERMAssessment = new ERMAssessmentDto
                    {

                        Title = o.Title,
                        Team = o.Team,
                        Immature = o.Immature,
                        Optimised = o.Optimised,
                        Managed = o.Managed,
                        Performed = o.Performed,
                        Aware = o.Aware,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetERMAssessmentForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_ERMAssessments_Edit)]
        public async Task<GetERMAssessmentForEditOutput> GetERMAssessmentForEdit(EntityDto input)
        {
            var ermAssessment = await _ermAssessmentRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetERMAssessmentForEditOutput { ERMAssessment = ObjectMapper.Map<CreateOrEditERMAssessmentDto>(ermAssessment) };

            if (output.ERMAssessment.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ERMAssessment.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditERMAssessmentDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ERMAssessments_Create)]
        protected virtual async Task Create(CreateOrEditERMAssessmentDto input)
        {
            var ermAssessment = ObjectMapper.Map<ERMAssessment>(input);

            if (AbpSession.TenantId != null)
            {
                ermAssessment.TenantId = (int?)AbpSession.TenantId;
            }

            await _ermAssessmentRepository.InsertAsync(ermAssessment);

        }

        [AbpAuthorize(AppPermissions.Pages_ERMAssessments_Edit)]
        protected virtual async Task Update(CreateOrEditERMAssessmentDto input)
        {
            var ermAssessment = await _ermAssessmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, ermAssessment);

        }

        [AbpAuthorize(AppPermissions.Pages_ERMAssessments_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _ermAssessmentRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_ERMAssessments)]
        public async Task<List<ERMAssessmentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new ERMAssessmentOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

    }
}