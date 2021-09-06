using GRC.OrganizationContext;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.OrganizationContext
{
    [AbpAuthorize(AppPermissions.Pages_ExternalIssues)]
    public class ExternalIssuesAppService : GRCAppServiceBase, IExternalIssuesAppService
    {
        private readonly IRepository<ExternalIssue> _externalIssueRepository;
        private readonly IExternalIssuesExcelExporter _externalIssuesExcelExporter;
        private readonly IRepository<IssueCategory, int> _lookup_issueCategoryRepository;


        public ExternalIssuesAppService(IRepository<ExternalIssue> externalIssueRepository, IExternalIssuesExcelExporter externalIssuesExcelExporter, IRepository<IssueCategory, int> lookup_issueCategoryRepository)
        {
            _externalIssueRepository = externalIssueRepository;
            _externalIssuesExcelExporter = externalIssuesExcelExporter;
            _lookup_issueCategoryRepository = lookup_issueCategoryRepository;

        }

        public async Task<PagedResultDto<GetExternalIssueForViewDto>> GetAll(GetAllExternalIssuesInput input)
        {

            var filteredExternalIssues = _externalIssueRepository.GetAll()
                        .Include(e => e.IssueCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(input.MinIssueTypeIdFilter != null, e => e.IssueTypeId >= input.MinIssueTypeIdFilter)
                        .WhereIf(input.MaxIssueTypeIdFilter != null, e => e.IssueTypeId <= input.MaxIssueTypeIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var pagedAndFilteredExternalIssues = filteredExternalIssues
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var externalIssues = from o in pagedAndFilteredExternalIssues
                                 join o1 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 select new GetExternalIssueForViewDto()
                                 {
                                     ExternalIssue = new ExternalIssueDto
                                     {
                                         IssueTypeId = o.IssueTypeId,
                                         Id = o.Id
                                     },
                                     IssueCategoryIssueCategoryName = s1 == null || s1.IssueCategoryName == null ? "" : s1.IssueCategoryName.ToString()
                                 };

            var totalCount = await filteredExternalIssues.CountAsync();

            return new PagedResultDto<GetExternalIssueForViewDto>(
                totalCount,
                await externalIssues.ToListAsync()
            );
        }

        public async Task<GetExternalIssueForViewDto> GetExternalIssueForView(int id)
        {
            var externalIssue = await _externalIssueRepository.GetAsync(id);

            var output = new GetExternalIssueForViewDto { ExternalIssue = ObjectMapper.Map<ExternalIssueDto>(externalIssue) };

            if (output.ExternalIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.ExternalIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssues_Edit)]
        public async Task<GetExternalIssueForEditOutput> GetExternalIssueForEdit(EntityDto input)
        {
            var externalIssue = await _externalIssueRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetExternalIssueForEditOutput { ExternalIssue = ObjectMapper.Map<CreateOrEditExternalIssueDto>(externalIssue) };

            if (output.ExternalIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.ExternalIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditExternalIssueDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ExternalIssues_Create)]
        protected virtual async Task Create(CreateOrEditExternalIssueDto input)
        {
            var externalIssue = ObjectMapper.Map<ExternalIssue>(input);


            if (AbpSession.TenantId != null)
            {
                externalIssue.TenantId = (int?)AbpSession.TenantId;
            }


            await _externalIssueRepository.InsertAsync(externalIssue);
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssues_Edit)]
        protected virtual async Task Update(CreateOrEditExternalIssueDto input)
        {
            var externalIssue = await _externalIssueRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, externalIssue);
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssues_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _externalIssueRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetExternalIssuesToExcel(GetAllExternalIssuesForExcelInput input)
        {

            var filteredExternalIssues = _externalIssueRepository.GetAll()
                        .Include(e => e.IssueCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(input.MinIssueTypeIdFilter != null, e => e.IssueTypeId >= input.MinIssueTypeIdFilter)
                        .WhereIf(input.MaxIssueTypeIdFilter != null, e => e.IssueTypeId <= input.MaxIssueTypeIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var query = (from o in filteredExternalIssues
                         join o1 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetExternalIssueForViewDto()
                         {
                             ExternalIssue = new ExternalIssueDto
                             {
                                 IssueTypeId = o.IssueTypeId,
                                 Id = o.Id
                             },
                             IssueCategoryIssueCategoryName = s1 == null || s1.IssueCategoryName == null ? "" : s1.IssueCategoryName.ToString()
                         });


            var externalIssueListDtos = await query.ToListAsync();

            return _externalIssuesExcelExporter.ExportToFile(externalIssueListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_ExternalIssues)]
        public async Task<List<ExternalIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown()
        {
            return await _lookup_issueCategoryRepository.GetAll()
                .Select(issueCategory => new ExternalIssueIssueCategoryLookupTableDto
                {
                    Id = issueCategory.Id,
                    DisplayName = issueCategory == null || issueCategory.IssueCategoryName == null ? "" : issueCategory.IssueCategoryName.ToString()
                }).ToListAsync();
        }

    }
}